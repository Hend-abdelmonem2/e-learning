using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Response;
using FluentResults;
using MediatR;
using Contract.User.Request;

namespace Application.User.Handlars
{
	public class VerifyOtpHandler : IRequestHandler<VerifyOTPCommand, Result<OTPResponse>>
	{
		private readonly IUserReposatory _userRepository;
		public VerifyOtpHandler(IUserReposatory userRepository)
		{
			_userRepository = userRepository;
		}
		public async Task<Result<OTPResponse>> Handle(VerifyOTPCommand request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				return Result.Fail("Invalid request");
			}

			var otprequest = new VerifiyOTPRequest
			(
				request.Email,
				 request.OTP
			);

			var result = await _userRepository.VerifyOTP(otprequest);
			if (result.IsFailed)
			{
				return Result.Fail(result.Errors);
			}
			return Result.Ok(result.Value);
		}
	}
}
