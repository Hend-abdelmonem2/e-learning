using Application.common;
using Application.common.Email;
using Infrastructure.Configurations.Authorization;
using Infrastructure.EmailServices;
using Infrastructure.ExecutionContext;
using Infrastructure.JwtToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;



namespace Infrastructure.DependancyInjection
{
	public static class ServiceContainer
	{
		public static IServiceCollection AddInfrastructure(this IServiceCollection services)
		{
			
			services.AddScoped<IExecutionContextAccessor, ExecutionContextAccessor>();


			services.AddAuthentication();

			services.AddAuthorization(options =>
			{
				options.AddPolicy(HasPermissionAttribute.HasPermissionPolicyName, policyBuilder =>
				{
					policyBuilder.Requirements.Add(new HasPermissionAuthorizationRequirement());
					policyBuilder.AddAuthenticationSchemes("Bearer");
				});
			});

			services.AddScoped<IAuthorizationHandler, HasPermissionAuthorizationHandler>();

			services.AddScoped<ITokenService, TokenService>();

			// Register Email sender and OTP service
			services.AddScoped<IEmailSender, EmailSenderService>();
		

			return services;
		}


	

	}
}
