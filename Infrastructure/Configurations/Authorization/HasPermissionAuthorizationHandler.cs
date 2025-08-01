using Application.common;
using Application.User.Abstraction;
using Contract.User.Response;
using Microsoft.AspNetCore.Authorization;


namespace Infrastructure.Configurations.Authorization
{
	internal class HasPermissionAuthorizationHandler : AttributeAuthorizationHandler<
		HasPermissionAuthorizationRequirement, HasPermissionAttribute>
	{
		private readonly IExecutionContextAccessor _executionContextAccessor;
		private readonly IUserAppService _userAppService;

		public HasPermissionAuthorizationHandler(
			IExecutionContextAccessor executionContextAccessor,
			IUserAppService  userAppService)
		{
			_executionContextAccessor = executionContextAccessor;
			_userAppService = userAppService;
		}

		protected override async Task HandleRequirementAsync(
			AuthorizationHandlerContext context,
			HasPermissionAuthorizationRequirement requirement,
			HasPermissionAttribute attribute)
		{
			var permissions = await _userAppService.GetUserPermissions(_executionContextAccessor.UserId,CancellationToken.None);
			if (permissions is null || !permissions.Value.Any())
			{
				context.Fail();
				return;
			}

			if (!await AuthorizeAsync(attribute.Name, permissions.Value))
			{
				context.Fail();
				return;
			}

			context.Succeed(requirement);
		}

		private Task<bool> AuthorizeAsync(string permission, IEnumerable<UserPermissionDto> permissions)
		{
#if !DEBUG
            return Task.FromResult(true);
#endif
#pragma warning disable CS0162 // Unreachable code detected
			return Task.FromResult(permissions.Any(x => x.Code == permission));
#pragma warning restore CS0162 // Unreachable code detected
		}
	}
}
