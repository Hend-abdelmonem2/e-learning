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
	options.ListenAnyIP(7067, listenOptions =>
	{
		listenOptions.UseHttps();
	});
});



builder.Services.AddHttpsRedirection(options =>
{
	options.RedirectStatusCode = StatusCodes.Status308PermanentRedirect;
	options.HttpsPort = 7067;//443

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

var app = builder.Build();


app.UseHttpsRedirection();

// ?? Global exception handler should be one of the first
app.UseMiddleware<ExceptionHandlingMiddleware>();


if (!app.Environment.IsDevelopment())
{
	app.UseHsts(); //  Production only
}


// Swagger and OpenAPI (only in development)
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.UseSwagger();
	app.UseSwaggerUI();
}

// ?? Response compression
app.UseResponseCompression();

// ?? Serve static assets (optional if needed)
app.MapStaticAssets();

// ?? IP blocking middleware (early)

app.UseMiddleware<SuspiciousActivityMiddleware>();
app.UseMiddleware<IpBlacklistMiddleware>();

// ?? Rate limiting (after blocking, before processing)
app.UseRateLimiter();

// ?? Request timing (for logging execution time)
app.UseMiddleware<RequestTimingMiddleware>();

// ?? CORS (before controllers)
app.UseCors("AllowAngularDev");

// ?? HTTPS redirection
app.UseHttpsRedirection();

// ?? Correlation ID middleware (set headers for tracing)
app.UseMiddleware<CorrelationMiddleware>();

// ?? Auth middlewares
app.UseAuthentication();
app.UseAuthorization();

// ?? Map endpoints/controllers
app.MapControllers();

app.Run();
