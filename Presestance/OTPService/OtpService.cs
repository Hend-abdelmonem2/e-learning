using Application.common.Email;
using Domain.Entities.User;
using DomainShared.Enums;
using FluentResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence.Data;

namespace Infrastructure.EmailServices
{
	public class OtpService : IOtpService
	{
		private readonly ApplicationDbContext _db;
		private readonly IEmailSender _emailSender;
		private readonly UserManager<AppUser> _userManager;
		private readonly ILogger<OtpService> _logger;

		public OtpService(ApplicationDbContext db, IEmailSender emailSender, UserManager<AppUser> userManager, ILogger<OtpService> logger)
		{
			_db = db;
			_emailSender = emailSender;
			_userManager = userManager;
			_logger = logger;
		}

		public async Task<Result> SendOtpAsync(AppUser user, purpose purpose)
		{
			var code = new Random().Next(100000, 999999).ToString();

			var otp = new EmailVerification
			{
				UserId = user.Id,
				Code = code,
				Expiration = DateTime.UtcNow.AddMinutes(10),
				IsUsed = false
			};

			try
			{
				await _db.EmailVerifications.AddAsync(otp);
				await _db.SaveChangesAsync();
				_logger.LogInformation("OTP generated and saved for user {UserId}", user.Id);
				_logger.LogInformation("Sending OTP to user {Email}", user.Email);
			}
			catch (Exception ex)
			{
				return Result.Fail(new Error("Failed to generate OTP").CausedBy(ex));
			}

			var subject = purpose switch
			{
				purpose.EmailConfirmation => "Confirm your email",
				purpose.ForgotPassword => "Reset your password",
				_ => "Your OTP Code"
			};

			var messageBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{
            font-family: Arial, sans-serif;
            background-color: #f4f4f7;
            color: #333333;
            padding: 20px;
        }}
        .container {{
            max-width: 600px;
            margin: auto;
            background: #ffffff;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }}
        h2 {{
            color: #2c3e50;
        }}
        .otp-code {{
            font-size: 24px;
            font-weight: bold;
            color: #1abc9c;
            margin: 20px 0;
        }}
        .footer {{
            font-size: 12px;
            color: #999999;
            margin-top: 30px;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <h2>{subject}</h2>
        <p>Hi {user.UserName},</p>
        <p>
            {(
							purpose == purpose.EmailConfirmation
							? "Thank you for registering. Please use the OTP code below to confirm your email address:"
							: "We received a request to reset your password. Please use the OTP code below to proceed:"
						)}
        </p>
        <div class='otp-code'>{code}</div>
        <p>This code will expire in <strong>10 minutes</strong>. Please do not share it with anyone.</p>
        <p>If you didn’t request this, you can safely ignore this email.</p>
    </div>
</body>
</html>";

			var result = await _emailSender.SendAsync(user.Email, subject, messageBody);

			if (result.IsFailed)
				{
					_logger.LogError("Failed to send OTP email to {Email}", user.Email);
					return Result.Fail(new Error("Failed to send OTP email").CausedBy(result.Errors));
				}
				_logger.LogInformation("OTP sent successfully to {Email}", user.Email);
				return Result.Ok();

		}

		public async Task<Result> VerifyOtpAsync(string email, string code)
		{
			var user = await _userManager.FindByEmailAsync(email);
			if (user == null)
			{
				_logger.LogError("User with email {Email} not found", email);
				return Result.Fail(new Error("User not found"));
			}

			var otp = await _db.EmailVerifications
				.FirstOrDefaultAsync(x => x.UserId == user.Id && x.Code == code);

			if (otp == null || otp.Expiration < DateTime.UtcNow)
			{
				_logger.LogError("Invalid or expired OTP for user {UserId}", user.Id);
				return Result.Fail(new Error("Invalid or expired OTP"));
			}

			try
			{
				otp.IsUsed = true;
				user.EmailConfirmed = true;
				await _db.SaveChangesAsync();
				_logger.LogInformation("OTP verified and user {UserId} email confirmed", user.Id);

			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error verifying OTP for user {UserId}", user.Id);
				return Result.Fail(new Error("Failed to verify OTP").CausedBy(ex));
			}

			_logger.LogInformation("OTP verified successfully for user {UserId}", user.Id);
			return Result.Ok();

		}
	}
}
