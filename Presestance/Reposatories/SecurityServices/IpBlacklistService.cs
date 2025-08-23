using Application.common;
using Application.common.Email;
using Domain.Entities.User;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence.Data;
using System.Net.Http.Json;


namespace Infrastructure.Blacklist
{
	public class IpBlacklistService : IIpBlacklistService
	{
		private readonly ApplicationDbContext _context;
		public IpBlacklistService(ApplicationDbContext context)
		{
			_context = context;

		}

		public async Task<Result> AddToBlacklist(string ip, string reason, TimeSpan? duration = null)
		{
			var entry = new BlacklistEntry
			{
				Ip = ip,
				Reason = reason,
				ExpireAt = duration.HasValue
	          ? DateTime.UtcNow.Add(duration.Value)
	            : null
			};
			await _context.BlacklistEntries.AddAsync(entry);
			var result = await _context.SaveChangesAsync();
			if (result > 0)
			{
				return Result.Ok();
			}
			else
			{
				return Result.Fail("Failed to add IP to blacklist.");
			}


		}

		public async Task<Result> ClearBlacklist()
		{
			var entries = await _context.BlacklistEntries
				.ToListAsync();
			_context.BlacklistEntries.RemoveRange(entries);
			var result = await _context.SaveChangesAsync();
			if (result > 0)
			{
				return Result.Ok();
			}
			else
			{
				return Result.Fail("Failed to clear blacklist.");
			}
		}

		public async Task<Result> DecreaseBlockedduration(string ip, TimeSpan value)
		{
			var entry = await _context.BlacklistEntries
				.OrderBy(x => x.Ip)
				.FirstOrDefaultAsync(e => e.Ip == ip);
			if (entry == null)
			{
				return Result.Fail("IP not found in blacklist.");
			}
			if (entry.ExpireAt.HasValue)
			{
				entry.ExpireAt = entry.ExpireAt.Value.Add(-value);
				if (entry.ExpireAt <= DateTime.UtcNow)
				{
					entry.ExpireAt = null; // Remove expiration if it goes past now
				}
			}
			_context.BlacklistEntries.Update(entry);
			var result = await _context.SaveChangesAsync();
			if (result > 0)
			{
				return Result.Ok();
			}
			else
			{
				return Result.Fail("Failed to decrease blocked duration.");
			}
		}

		public async Task<Result<IEnumerable<BlacklistEntry>>> GetBlacklistedIps()
		{
			var entries = await _context.BlacklistEntries
				.AsNoTracking()
				.ToListAsync();
			if (entries.Any())
			{
				return Result.Ok(entries.AsEnumerable());
			}
			else
			{
				return Result.Fail("No blacklisted IPs found.");
			}
		}

		public async Task<Result<BlacklistEntry?>> GetBlacklistEntry(string ip)
		{
			var entry = await _context.BlacklistEntries
				.OrderBy(x => x.Ip)
				.AsNoTracking()
				.FirstOrDefaultAsync(e => e.Ip == ip);
			if (entry != null)
			{
				return Result.Ok(entry);
			}
			else
			{
				return Result.Fail("IP not found in blacklist.");
			}
		}

		public async Task<Result> IncreaseBlockedduration(string ip, TimeSpan value)
		{
			var entry = await _context.BlacklistEntries
				.OrderBy(x => x.Ip)
				.FirstOrDefaultAsync(e => e.Ip == ip);
			if (entry == null)
			{
				return Result.Fail("IP not found in blacklist.");
			}
			if (entry.ExpireAt.HasValue)
			{
				entry.ExpireAt = entry.ExpireAt.Value.Add(value);
			}
			else
			{
				entry.ExpireAt = DateTime.UtcNow.Add(value); // Set new expiration if it was null
			}
			_context.BlacklistEntries.Update(entry);
			var result = await _context.SaveChangesAsync();
			if (result > 0)
			{
				return Result.Ok();
			}
			else
			{
				return Result.Fail("Failed to increase blocked duration.");
			}
		}

		public async Task<Result<bool>> IsBlacklisted(string ip)
		{
			try
			{
			   var result = await _context.BlacklistEntries
			    .AsNoTracking()
			     .OrderBy(x => x.Ip)
			     .AnyAsync(e => e.Ip == ip && (e.ExpireAt == null || e.ExpireAt > DateTime.UtcNow));

				if (result)
				{
					return Result.Ok(true);
				}
				else
				{
					return Result.Ok(false);
				}

			}
			catch (Exception ex)
			{
				return Result.Fail($"Error checking blacklist: {ex.Message}");
			}



		
		}

		public async Task<Result> RemoveFromBlacklist(string ip)
		{
			var entry = await _context.BlacklistEntries
				.OrderBy(x => x.Ip)
				.FirstOrDefaultAsync(e => e.Ip == ip);
			if (entry == null)
			{
				return Result.Fail("IP not found in blacklist.");
			}
			_context.BlacklistEntries.Remove(entry);
			var result = await _context.SaveChangesAsync();
			if (result > 0)
			{
				return Result.Ok();
			}
			else
			{
				return Result.Fail("Failed to remove IP from blacklist.");
			}
		}
	}


}
