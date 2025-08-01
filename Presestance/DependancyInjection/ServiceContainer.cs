using Application.Behavoirs;
using Application.common;
using Application.common.Email;
using Application.User;
using Application.User.Abstraction;
using Application.User.Reposatories;
using Domain.Entities.User;
using Infrastructure.EmailServices;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Persistence.Data;
using Persistence.Reposatories.User;
using System.Text;

namespace Persistence.DependancyInjection
{
	public static class ServiceContainer
	{

		public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
		{

			// Registering the DbContext with SQL Server
			services.AddDbContext<ApplicationDbContext>(options =>
			options.UseSqlServer(
				configuration.GetConnectionString("Constr"),
				sqlOptions => sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
			));

			services.AddMemoryCache();

			//add identity services
			services.AddIdentity<AppUser, IdentityRole<Guid>>()
			.AddEntityFrameworkStores<ApplicationDbContext>()
			.AddDefaultTokenProviders();

			// Configure Identity options
			services.Configure<IdentityOptions>(options =>
			{

				options.Password.RequireDigit = true;
				options.Password.RequiredLength = 10;
				options.Password.RequireNonAlphanumeric = true;
				options.Password.RequireUppercase = true;
				options.Password.RequireLowercase = true;
				options.Password.RequiredUniqueChars = 3;


				options.User.RequireUniqueEmail = true;


				options.SignIn.RequireConfirmedEmail = true;
				options.SignIn.RequireConfirmedPhoneNumber = false;
				options.SignIn.RequireConfirmedAccount = true;


				options.Lockout.MaxFailedAccessAttempts = 5;
				options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
				options.Lockout.AllowedForNewUsers = true;
			});

			// Add JWT Validation
			services.AddJWTValidation(configuration);

			services.AddMediatR(cfg =>
			  cfg.RegisterServicesFromAssembly(typeof(UserAppService).Assembly));

			services.AddTransient(
			 typeof(IPipelineBehavior<,>),
			  typeof(LoggingPiplineBehavior<,>));

			services.AddTransient(
				typeof(IPipelineBehavior<,>),
				typeof(CachingBehavior<,>));

			services.AddScoped<IOtpService, OtpService>();

			services.AddScoped<IUserAppService, UserAppService>();
			services.AddScoped<IUserReposatory, UserReposatory>();

	


			return services;
		}

	


		private static IServiceCollection AddJWTValidation(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
			}
			)
			 .AddJwtBearer(options =>
			 {
				 var key = Encoding.UTF8.GetBytes(configuration["JWT:Key"]!);
				 string issuer = configuration["JWT:issuer"]!;
				 string audience = configuration["JWT:audience"]!;

				 options.SaveToken = true;
				 options.RequireHttpsMetadata = false;
				 options.TokenValidationParameters = new TokenValidationParameters
				 {
					 ValidateIssuer = true,
					 ValidateAudience = true,
					 //ValidateLifetime = true, 
					 //ValidateIssuerSigningKey = true,
					 ValidIssuer = issuer
					?? throw new InvalidOperationException("JWT:ValidIssuer configuration is missing."),
					 ValidAudience = audience
					?? throw new InvalidOperationException("JWT:ValidAudience configuration is missing."),
					 IssuerSigningKey = new SymmetricSecurityKey(key
					?? throw new InvalidOperationException("JWT:Secret configuration is missing."))
				 };
			 });


			return services;
		}
	}
}
