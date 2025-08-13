using Application.common;
using Application.common.Email;
using Application.User.Reposatories;
using Contract.User.Request;
using Contract.User.Response;
using Domain.Entities;
using Domain.Entities.User;
using FluentResults;
using Infrastructure.JwtToken;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Reposatories.User
{
	public sealed class UserReposatory : IUserReposatory
	{
		private readonly ITokenService tokenService;
		private readonly UserManager<AppUser> userManager;
		private readonly SignInManager<AppUser> _signInManager;
		private readonly RoleManager<IdentityRole<Guid>> roleManager;
		private readonly ApplicationDbContext dbContext;
		private readonly IOtpService otpService;
		private readonly IExecutionContextAccessor executionContextAccessor;
	

		public UserReposatory(ITokenService tokenService, UserManager<AppUser> userManager, ApplicationDbContext dbContext, IOtpService otpService, 
			IExecutionContextAccessor executionContextAccessor,
			SignInManager<AppUser> signInManager, RoleManager<IdentityRole<Guid>> roleManager)
		{
			this.tokenService = tokenService;
			this.userManager = userManager;
			this.dbContext = dbContext;
			this.otpService = otpService;
			this.executionContextAccessor = executionContextAccessor;
			this._signInManager = signInManager;
			this.roleManager = roleManager;
		
		}


		public async Task<Result<TokensDto>> Login(LoginRequest request)
		{
			if (request is null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
			{
				return Result.Fail("Invalid login request");
			}
			var user = await userManager.FindByEmailAsync(request.Email);
			if (user == null)
			{
				return Result.Fail("User not found");
			}
			var result = await userManager.CheckPasswordAsync(user, request.Password);
			if (!result)
			{
				return Result.Fail("Invalid password");
			}
			var accesstoken =await tokenService.CreateAccessToken(user);
			if (accesstoken is null)
			{
				return Result.Fail("Failed to create access token");
			}

			var refreshtoken =await tokenService.GenerateRefreshToken();
			if (refreshtoken is null)
			{
				return Result.Fail("Failed to create refresh token");
			}




			var refreshTokenEntity = new RefreshToken
			{
				Token = refreshtoken,
				Expires = DateTime.UtcNow.AddDays(7),
				UserId = user.Id,
				Created = DateTime.UtcNow,
			};
			await dbContext.RefreshTokens.AddAsync(refreshTokenEntity);
			await dbContext.SaveChangesAsync();



			return Result.Ok(new TokensDto(accesstoken, refreshtoken));

		}

		public async Task<Result<TokensDto>> RefreshToken(string refreshToken)
		{
			if (string.IsNullOrEmpty(refreshToken))
			{
				return Result.Fail("Refresh token cannot be null or empty");
			}
			var tokenEntity = await dbContext.RefreshTokens
				.FirstOrDefaultAsync(rt => rt.Token.Equals(refreshToken) && rt.Expires > DateTime.UtcNow);
			if (tokenEntity == null)
			{
				return Result.Fail("Invalid or expired refresh token");
			}
			var user = await userManager.FindByIdAsync(tokenEntity.UserId.ToString());
			if (user == null)
			{
				return Result.Fail("User not found");
			}
			var newAccessToken = await tokenService.CreateAccessToken(user);
			if (newAccessToken is null)
			{
				return Result.Fail("Failed to create new access token");
			}
			var newRefreshToken = await tokenService.GenerateRefreshToken();
			if (newRefreshToken is null)
			{
				return Result.Fail("Failed to create new refresh token");
			}
			tokenEntity.Token = newRefreshToken;
			tokenEntity.Expires = DateTime.UtcNow.AddDays(7);
			await dbContext.SaveChangesAsync();
			return Result.Ok(new TokensDto(newAccessToken, newRefreshToken));
		}

		public async Task<Result> Register(AppUser user)
		{
			if (user is null)
			{
				return Result.Fail("User cannot be null");
			}

	
			var password = user.PasswordHash;
			user.PasswordHash = null; 

			var result = await userManager.CreateAsync(user, password);
			if (!result.Succeeded)
			{
				var errors = result.Errors.Select(e => e.Description).ToList();
				return Result.Fail(new Error("Registration failed").CausedBy(string.Join(", ", errors)));
			}

			
			var otpResult = await otpService.SendOtpAsync(user);
			if (otpResult.IsFailed)
			{
				var otpErrors = otpResult.Errors.Select(e => e.Message).ToList();
				return Result.Fail(new Error("OTP sending failed").CausedBy(string.Join(", ", otpErrors)));
			}

			return Result.Ok();
		}


		public async Task<Result> ResetPassword(ResetPasswordRequest request)
		{
			if (request is null || string.IsNullOrEmpty(request.Email) || 
				string.IsNullOrEmpty(request.NewPassword) )
			{
				return Result.Fail("Invalid Reset Password request");
			}

			if (request.NewPassword != request.ConfirmPassword)
			{
				return Result.Fail("Confirm Password dose't matck new password");
			}

			var email= request.Email;


			var user=await userManager.FindByEmailAsync(email);
			if (user == null)
			{
				return Result.Fail("User not found");
			}

			//Reset new password

			var resettoken=await userManager.GeneratePasswordResetTokenAsync(user);


			var resetresult=await userManager.ResetPasswordAsync(user, resettoken, request.NewPassword);
			if (!resetresult.Succeeded)
			{
				var errors = resetresult.Errors.Select(e => e.Description).ToList();
				return Result.Fail(new Error("Reset Password failed").CausedBy(string.Join(", ", errors)));
			}

			return Result.Ok();

		}

		public async Task<Result> ChangePassword(ChangePasswordRequest request)
		{
			if (request is null || string.IsNullOrEmpty(request.CurrentPassword) ||
				string.IsNullOrEmpty(request.CurrentPassword))

			{
				return Result.Fail("Invalid Change Password request");
			}

			var currentpassword= request.CurrentPassword;
			var newpassword= request.NewPassword;

			var userid = executionContextAccessor.UserId;

			if (userid == Guid.Empty)
			{
				return Result.Fail("user is not found ");
			}

			var user = await userManager.FindByIdAsync(userid.ToString());

			if (user == null)
			{
				return Result.Fail("user is not found ");
			}

			var isCurrentPasswordValid = await userManager.CheckPasswordAsync(user, currentpassword);

			if (!isCurrentPasswordValid)
			{
				return Result.Fail("Current password is Invalid ");
			}

			var changeResult = await userManager.ChangePasswordAsync(user, currentpassword, newpassword);
			if (!changeResult.Succeeded)
			{
				var errors = changeResult.Errors.Select(e => e.Description);
				return Result.Fail(new Error("Password change failed").CausedBy(string.Join(", ", errors)));
			}

			return Result.Ok();

		}

		public async Task<Result<OTPResponse>> SendOTP(string Email)
		{
			if (string.IsNullOrEmpty(Email))
			{
				return Result.Fail("Email cannot be null or empty");
			}
			var user = await userManager.FindByEmailAsync(Email);
			if (user == null)
			{
				return Result.Fail("User not found");
			}
			 await otpService.SendOtpAsync(user);
			
			var otpResponse = new OTPResponse("OTP sent successfully")
		;
			return Result.Ok(otpResponse);
		}

		public async Task<Result<OTPResponse>> ConfirmEmail(ConfirmEmailRequest request)
		{
			if (request is null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.OTP))
			{
				return Result.Fail("Invalid Confirm Email request");
			}
			var email = request.Email;
			var otp = request.OTP;
			var user = await userManager.FindByEmailAsync(email);
			if (user == null)
			{
				return Result.Fail("User not found");
			}
			var result = await otpService.VerifyOtpAsync(email, otp);
			if (result.IsFailed)
			{
				var errors = result.Errors.ToList();
				return Result.Fail(new Error("Confirm Email failed").CausedBy(string.Join(", ", errors)));
			}
			user.EmailConfirmed = true;
			await userManager.UpdateAsync(user);

			var otpResponse = new OTPResponse("Email confirmed successfully");

			return Result.Ok(otpResponse);
		}

		public async Task<Result> Logout()
		{
			var userId = executionContextAccessor.UserId;

			if (userId == Guid.Empty)
				return Result.Fail("User is not found");

			var user = await userManager.FindByIdAsync(userId.ToString());
			if (user == null)
				return Result.Fail("User is not found");

			// Remove refresh tokens
			var refreshTokens = await dbContext.RefreshTokens
				.Where(rt => rt.UserId == user.Id)
				.ToListAsync();

			if (refreshTokens.Any())
			{
				dbContext.RefreshTokens.RemoveRange(refreshTokens);
				await dbContext.SaveChangesAsync();
			}

			// Delete the user account
			var result = await userManager.DeleteAsync(user);
			if (!result.Succeeded)
				return Result.Fail("Failed to delete user");

			return Result.Ok();
		}


		public async Task<Result> AddRoleToUser(AddRoleToUserRequest request)
		{
			if (request is null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Role.ToString()))
			{
				return Result.Fail("Invalid Add Role to User request");
			}
			var email = request.Email;
			var role = request.Role;
			var user = await userManager.FindByEmailAsync(email);
			if (user == null)
			{
				return Result.Fail("User not found");
			}
			if (!await roleManager.RoleExistsAsync(role.ToString()))
			{
				return Result.Fail($"Role '{role}' does not exist");
			}
			var result = await userManager.AddToRoleAsync(user, role.ToString());
			if (!result.Succeeded)
			{
				var errors = result.Errors.Select(e => e.Description).ToList();
				return Result.Fail(new Error("Add Role to User failed").CausedBy(string.Join(", ", errors)));
			}
			return Result.Ok();
		}

		public async Task<Result<OTPResponse>> VerifyOTP(VerifiyOTPRequest request)
		{
			if (request is null || string.IsNullOrEmpty(request.email) || string.IsNullOrEmpty(request.otp))
			{
				return Result.Fail("Invalid Verify OTP request");
			}
			var email = request.email;
			var otp = request.otp;
			var user = await userManager.FindByEmailAsync(email);
			if (user == null)
			{
				return Result.Fail("User not found");
			}
			var result = await otpService.VerifyOtpAsync(email, otp);
			if (result.IsFailed)
			{
				var errors = result.Errors.ToList();
				return Result.Fail(new Error("Verify OTP failed").CausedBy(string.Join(", ", errors)));
			}

			var otpResponse = new OTPResponse("OTP verified successfully");

			return Result.Ok(otpResponse);
		}
	}
}
