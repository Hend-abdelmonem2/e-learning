using Application.common;
using Background.BackgroundJobs.OutBoxJobs;
using Hangfire;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.



RecurringJob.AddOrUpdate<OutboxProcessor>(
	recurringJobId: "ProcessOutbox",
	methodCall: x => x.ProcessOutboxMessages(CancellationToken.None),
	cronExpression: "*/10 * * * * *" // every 10 seconds
);


builder.Services.Decorate(typeof(IDomainEventHandler<>), typeof(INotificationHandler<>));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}
//app.UseHangfireDashboard();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
