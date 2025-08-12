using Application.common.Email;
using Application.User.Abstraction;
using Contract.User.Request;
using Domain;
using DomainShared.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;



namespace Presentation.Controllers
{
	[ApiController]
	[Route("api/User")]

	public class UserController : ControllerBase
	{
		private readonly IUserAppService _userAppService;
		private readonly IOtpService _otpService;


		public UserController(IUserAppService userAppService, IOtpService otpService)
		{
			_userAppService = userAppService;
			_otpService = otpService;
		}




		[HttpPost("Login")]
		public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
		{
			var result = await _userAppService.Login(request, cancellationToken);
			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetCreatedOrValidationProblem(this, nameof(Login));

		}
		[HttpPost("Register")]

		public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
		{
			var result = await _userAppService.Register(request, cancellationToken);
			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetSuccessOrValidationProblem(this);
		}
		[HttpPost("RefreshToken")]
		[Authorize]
		public async Task<IActionResult> RefreshToken(RefreshTokenRequest refreshToken, CancellationToken cancellationToken)
		{
			var result = await _userAppService.RefreshToken(refreshToken, cancellationToken);
			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetCreatedOrValidationProblem(this, nameof(RefreshToken));
		}

		/// <summary>
		/// Sends a one-time password (OTP) to the user's email for verification.
		/// </summary>
		/// <param name="request">The request containing the user's email.</param>
		/// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
		[HttpPost("send-otp/{Email}")]

		public async Task<IActionResult> SendOtp(string Email,CancellationToken cancellationToken)
		{
			var result = await _userAppService.SendOTP(Email, cancellationToken);

			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetCreatedOrValidationProblem(this, nameof(SendOtp));
		}
		[HttpPost("Reset-Password")]

		public async Task<IActionResult> ResetPassword([FromBody]ResetPasswordRequest request,CancellationToken cancellationToken)
		{
			var result = await _userAppService.ResetPassword(request, cancellationToken);
			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetSuccessOrValidationProblem(this);
		}

		[HttpPost("Change-Password")]
		[Authorize]

		public async Task<IActionResult> ChangePassword([FromBody]ChangePasswordRequest request,CancellationToken cancellationToken)
		{
			var result = await _userAppService.ChangePassword(request, cancellationToken);
			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetSuccessOrValidationProblem(this);
		}

		[HttpPost("Confirm-Email")]

		public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request, CancellationToken cancellationToken)
		{
			var result = await _userAppService.ConfirmEmail(request, cancellationToken);
			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetSuccessOrValidationProblem(this);
		}

		[HttpPost("Logout")]
		[Authorize]

		public async Task<IActionResult> Logout(CancellationToken cancellationToken)
		{
			var result=await _userAppService.Logout(cancellationToken);
			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetSuccessOrValidationProblem(this);

		}

		[Authorize(Roles = nameof(UserRoles.SuperAdmin))]
		[HttpPost("Add-Role-To-User")]
		public async Task<IActionResult> AddRoleToUser([FromBody] AddRoleToUserRequest request,CancellationToken cancellationToken)
		{
			var result = await _userAppService.AddRoleToUser(request);
			if (result.HasError<NotFoundError>())
			{
				return NotFound();
			}
			return result.GetSuccessOrValidationProblem(this);
		}



	}
}
