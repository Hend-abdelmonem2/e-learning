using Application.common;
using Infrastructure.Blacklist;
using Infrastructure.DependancyInjection;
using Infrastructure.ExecutionContext;
using Infrastructure.Middlewares;
using Persistence.DependancyInjection;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
	options.ListenAnyIP(443, listenOptions =>
	{
		listenOptions.UseHttps();
	});
});



builder.Services.AddHttpsRedirection(options =>
{
	options.RedirectStatusCode = StatusCodes.Status308PermanentRedirect;
	options.HttpsPort = 443;

});

// Register Services
builder.Services.AddHttpContextAccessor();

// Logging with Serilog
builder.Host.UseSerilog((context, configuration) =>
	configuration.ReadFrom.Configuration(context.Configuration));

// Controllers + Swagger + OpenAPI
if (builder.Environment.IsDevelopment())
{
	builder.Services.AddControllers();
	builder.Services.AddSwaggerGen();
	builder.Services.AddOpenApi();
}



// CORS
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAngularDev", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});





// Persistence & Infrastructure
builder.Services.AddPersistenceServices(builder.Configuration)
				.AddInfrastructure();

// Compression & Rate Limiting
builder.Services.AddResponseCompression();


builder.WebHost.ConfigureKestrel(options =>
{
	options.AddServerHeader = false;// Disable server header don't leak server info
});

var app = builder.Build();


// Security Headers
app.UseXContentTypeOptions();
app.UseXfo(options => options.Deny());
app.UseXXssProtection(options => options.EnabledWithBlockMode());
app.UseCsp(options => options.DefaultSources(s => s.Self()));

// HTTPS Redirection 
app.UseHttpsRedirection();

// Exception Handling Middleware 
app.UseMiddleware<ExceptionHandlingMiddleware>();

// HSTS 
if (!app.Environment.IsDevelopment())
{
	app.UseHsts();
}

// Swagger UI 
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.UseSwagger();
	app.UseSwaggerUI();
}

// Response Compression
app.UseResponseCompression();

// Static Files
app.MapStaticAssets();

// IP Blocking 
app.UseMiddleware<SuspiciousActivityMiddleware>();
app.UseMiddleware<IpBlacklistMiddleware>();

// Rate Limiting 
app.UseRateLimiter();

// Request Timing Middleware 
app.UseMiddleware<RequestTimingMiddleware>();

// Correlation Middleware 
app.UseMiddleware<CorrelationMiddleware>();

// CORS
app.UseCors("AllowAngularDev");

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();

