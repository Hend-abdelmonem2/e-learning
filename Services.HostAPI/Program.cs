
using Infrastructure.DependancyInjection;
using Infrastructure.ExecutionContext;
using Persistence.DependancyInjection;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddHttpContextAccessor();

// Serilog logging
builder.Host.UseSerilog((context, configuration) =>
	configuration.ReadFrom.Configuration(context.Configuration));




// Controllers + Swagger + OpenAPI
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// DI for Persistence + Infrastructure
builder.Services.AddPersistenceServices(builder.Configuration)
				.AddInfrastructure();


builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAngularDev", policy =>
	{
		policy.WithOrigins("http://localhost:4200")
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.UseSwagger();
	app.UseSwaggerUI();
}



app.UseCors("AllowAngularDev");


app.UseHttpsRedirection();

app.UseMiddleware<CorrelationMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
