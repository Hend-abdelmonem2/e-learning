using Application.common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace Infrastructure.Middlewares
{
	public class SuspiciousActivityMiddleware : IMiddleware
	{
		private readonly ILogger<SuspiciousActivityMiddleware> _logger;
		private readonly IIpBlacklistService _ipBlacklistService;
		private readonly IMemoryCache _cache;

		public SuspiciousActivityMiddleware(
			ILogger<SuspiciousActivityMiddleware> logger,
			IIpBlacklistService ipBlacklistService,
			IMemoryCache cache)
		{
			_logger = logger;
			_ipBlacklistService = ipBlacklistService;
			_cache = cache;
		}

		public async Task InvokeAsync(HttpContext context, RequestDelegate next)
		{
			var ip = context.Connection.RemoteIpAddress?.ToString();
			if (string.IsNullOrEmpty(ip))
			{
				_logger.LogWarning("Request from an unknown IP address.");
				context.Response.StatusCode = StatusCodes.Status400BadRequest;
				await context.Response.WriteAsync("Bad Request: Unknown IP address.");
				return;
			}

			var path = context.Request.Path.ToString();

			// 1 - Brute Force Login Detection
			if (path.Contains("/Login", StringComparison.OrdinalIgnoreCase) &&
				context.Request.Method == "POST")
			{
				await next(context);

				if (context.Response.StatusCode == StatusCodes.Status400BadRequest)
				{
					await TrackAndBlock(ip, "Too many failed login attempts", 5,
						TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(30), "failed_login");
					return;
				}
				return;
			}

			// 2 - DoS Detection
			await TrackAndBlock(ip, "Too many requests (possible DoS)", 100,
				TimeSpan.FromMinutes(1), TimeSpan.FromHours(2), "req_count");

			// 3 - Restricted Endpoints (disabled but ready to enable)
			// if (path.Contains("/admin/config") || path.Contains("/etc/passwd") || path.Contains("/phpmyadmin"))
			// {
			//     await BlockImmediately(ip, $"Access to restricted path: {path}", TimeSpan.FromDays(7));
			// }

			// 4 - Dangerous File Uploads
			try
			{
				if (context.Request.HasFormContentType && context.Request.Form.Files.Count > 0)
				{
					foreach (var file in context.Request.Form.Files)
					{
						var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
						if (ext is ".exe" or ".bat" or ".js" or ".sh" or ".php")
						{
							await BlockImmediately(ip, $"Dangerous file upload: {file.FileName}", TimeSpan.FromDays(7));
						}
					}
				}
			}
			catch (InvalidOperationException ex)
			{
				_logger.LogError(ex, "Error reading form files for request from {IP}", ip);
			}

			// 5 - SQL Injection / XSS Detection
			var suspiciousPatterns = new[]
			{
				@"(\%27)|(\')|(\-\-)|(\%23)|(#)",            // SQL meta characters
                @"\b(UNION|SELECT|INSERT|DELETE|UPDATE|DROP|EXEC)\b", // SQL keywords
                @"<script.*?>.*?</script.*?>"               // XSS script tags
            };

			string requestData = context.Request.QueryString.ToString();

			try
			{
				if (context.Request.HasFormContentType)
				{
					foreach (var field in context.Request.Form)
						requestData += field.Value;
				}
			}
			catch (InvalidOperationException ex)
			{
				_logger.LogError(ex, "Error reading form data for request from {IP}", ip);
			}

			foreach (var pattern in suspiciousPatterns)
			{
				if (Regex.IsMatch(requestData, pattern, RegexOptions.IgnoreCase))
				{
					await BlockImmediately(ip, "SQL Injection or XSS detected", null); // Permanent block
					return;
				}
			}

			await next(context);
		}

		private async Task TrackAndBlock(string ip, string reason, int limit, TimeSpan window, TimeSpan? banDuration, string cacheKeyPrefix)
		{
			var key = $"{cacheKeyPrefix}:{ip}";

			var count = _cache.GetOrCreate(key, entry =>
			{
				entry.AbsoluteExpirationRelativeToNow = window;
				return 0;
			});

			count++;
			_cache.Set(key, count);

			if (count > limit)
			{
				await BlockImmediately(ip, reason, banDuration);
			}
		}

		private async Task BlockImmediately(string ip, string reason, TimeSpan? duration)
		{
			var isBlacklisted = await _ipBlacklistService.IsBlacklisted(ip);

			if (isBlacklisted.IsFailed)
			{
				_logger.LogError($"[SECURITY] Failed to check if {ip} is blacklisted. Blocking as precaution. Error: {string.Join(", ", isBlacklisted.Errors.Select(e => e.Message))}");
				await _ipBlacklistService.AddToBlacklist(ip, reason, duration);
				return;
			}

			if (!isBlacklisted.Value) // Not already blacklisted
			{
				_logger.LogWarning($"[SECURITY] Blocking IP {ip} - Reason: {reason}");
				await _ipBlacklistService.AddToBlacklist(ip, reason, duration);
			}
			else
			{
				_logger.LogInformation($"[SECURITY] IP {ip} is already blacklisted. Skipping block.");
			}
		}
	}
}
