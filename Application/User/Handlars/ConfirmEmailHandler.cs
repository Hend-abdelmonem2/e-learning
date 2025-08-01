using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Request;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class ConfirmEmailHandler : IRequestHandler<ConfirmEmailCommand, Result>
	{
		private readonly IUserReposatory _userRepository;
		private readonly ILogger<ConfirmEmailHandler> _logger;
		public ConfirmEmailHandler(IUserReposatory userRepository, ILogger<ConfirmEmailHandler> logger)
		{
			_userRepository = userRepository;
			_logger = logger;
		}
		public async Task<Result> Handle(ConfirmEmailCommand command, CancellationToken cancellationToken)
		{
			if (command == null)
			{
				_logger.LogWarning("Confirm Email command is null or Empty ");
				return Result.Fail("Invailed command ");
			}
			_logger.LogInformation("Handling Confirm Email for Email: {Email}", command.Email);

			var request = new ConfirmEmailRequest
			{
				Email = command.Email,
				OTP = command.OTP
			};

			var result = await _userRepository.ConfirmEmail(request);
			if (result.IsFailed)
			{
				_logger.LogError("Confirm Email failed for Email: {Email} with errors: {@Errors}", command.Email, result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("Confirm Email successful for Email: {Email}", command.Email);
			return Result.Ok();
		}
	}

}

