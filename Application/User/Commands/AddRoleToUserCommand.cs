using DomainShared.Enums;
using FluentResults;
using MediatR;

namespace Application.User.Commands
{
	public class AddRoleToUserCommand : IRequest<Result>
	{
		public AddRoleToUserCommand(string email, UserRoles role)
		{
			Email = email;
			Role = role;
		}
		public string Email { get; set; } = string.Empty;
		public UserRoles Role
		{
			get; set;
		}
	}
}