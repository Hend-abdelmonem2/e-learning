using Application.common;
using Application.common.Email;
using Infrastructure.EmailServices;
using Infrastructure.ExecutionContext;
using Infrastructure.JwtToken;
using Infrastructure.Middlewares;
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

			services.AddScoped<RequestTimingMiddleware>();


			services.AddTransient<ExceptionHandlingMiddleware>();


			services.AddAuthentication();

			services.AddAuthorization();


			services.AddScoped<ITokenService, TokenService>();

			// Register Email sender and OTP service
			services.AddScoped<IEmailSender, EmailSenderService>();

			services.AddScoped<IpBlacklistMiddleware>();
			services.AddScoped<SuspiciousActivityMiddleware>();


			return services;
		}


	

	}
}
