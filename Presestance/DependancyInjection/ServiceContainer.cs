using Application.Behavoirs;
using Application.common;
using Application.common.Email;
using Application.Question;
using Application.Question.Repos;
using Application.Question.Services;
using Application.Review;
using Application.Review.Repos;
using Application.Review.Services;
using Application.User;
using Application.User.Abstraction;
using Application.User.Reposatories;
using Domain.Entities.User;
using Infrastructure.Blacklist;
using Infrastructure.EmailServices;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Persistence.Data;
using Persistence.Interceptors;
using Persistence.Reposatories.Questions;
using Persistence.Reposatories.Review;
using Persistence.Reposatories.User;
using System.IO.Compression;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

namespace Persistence.DependancyInjection
{
	public static class ServiceContainer
	{

		public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
		{

			// Registering the DbContext with SQL Server
			services.AddDbContext<ApplicationDbContext>((sp, options) =>
			{
				var interseptor = sp.GetRequiredService<ConvertDomainEventsToOutboxMessageInterceptor>();

				options.UseSqlServer(
							configuration.GetConnectionString("Constr")
						).AddInterceptors(interseptor);
			});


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

				// protected from brute force attacks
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
				typeof(CachingBehavior<,>));

			services.AddTransient
				(typeof(IPipelineBehavior<,>),
				typeof(ValidationBehavior<,>));

			services.AddTransient(typeof(IPipelineBehavior<,>),
				typeof(LoggingBehavior<,>));

			services.AddTransient(typeof(IPipelineBehavior<,>),
				typeof(PerformanceBehavior<,>));

			services.AddTransient(typeof(IPipelineBehavior<,>), 
				typeof(RetryBehavior<,>));


			services.AddScoped<IOtpService, OtpService>();

			services.AddScoped<IUserAppService, UserAppService>();
			services.AddScoped<IUserReposatory, UserReposatory>();
			services.AddScoped<IReviewRepository,ReviewRepository>();
			services.AddScoped<ICourseRepository, CourseRepository>();
			services.AddScoped<IQuestionRepository,QuestionRepository>();
			services.AddScoped<IReviewAppService,ReviewAppService>();
			services.AddScoped<IQuestionAppService, QuestionAppService>();



			// Configure Response Compression
			services.Configure<BrotliCompressionProviderOptions>(options =>
			{
				options.Level = CompressionLevel.Fastest;
			});

			services.Configure<GzipCompressionProviderOptions>(options =>
			{
				options.Level = CompressionLevel.Fastest;
			});

			services.AddResponseCompression(options =>
			{
				options.EnableForHttps = true;

				options.Providers.Add<BrotliCompressionProvider>();
				options.Providers.Add<GzipCompressionProvider>();

				options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
				{
					"application/json",
					"image/svg+xml",
				});
			});


			//services.AddRateLimiter(options =>
			//{
			//	options.AddFixedWindowLimiter(policyName: "fixed", limiterOptions =>
			//	{
			//		limiterOptions.PermitLimit = 5; 
			//		limiterOptions.Window = TimeSpan.FromSeconds(10); 
			//		limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
			//		limiterOptions.QueueLimit = 0; 
			//	});
			//});


			// Configure Rate Limiting
			services.AddRateLimiter(options =>
			{
				options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
		       RateLimitPartition.GetFixedWindowLimiter(
			    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
			factory: _ => new FixedWindowRateLimiterOptions
			{
				PermitLimit = 100,
				Window = TimeSpan.FromMinutes(1),
				QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
				QueueLimit = 10
			}));

			});

			services.AddScoped<IIpBlacklistService, IpBlacklistService>();



			services.AddControllers()
	           .AddJsonOptions(opt =>
	           {
		          opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
	           });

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
