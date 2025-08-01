using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Migrator
{
	public static class ConfigurationLog
	{
		public static void AddConfigurationLog(string filename, string environmentName)
		{
			// Set up log directory
			var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
			Directory.CreateDirectory(logDirectory); // Ensure directory exists

			// Configure logger
			Log.Logger = new LoggerConfiguration()
				.MinimumLevel.Debug() // Base level
				.MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
				.MinimumLevel.Override("System", LogEventLevel.Warning)
				.MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
				.Enrich.FromLogContext()
				.Enrich.WithProperty("Environment", environmentName)
				.Enrich.WithMachineName()
				.Enrich.WithProcessId()
				.Enrich.WithThreadId()
				.WriteTo.Console(
					outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] " +
								   "(ReqId: {RequestId}, User: {Username}, " +
								   "Env: {Environment}) {Message:lj}{NewLine}{Exception}",
					theme: AnsiConsoleTheme.Code,
					restrictedToMinimumLevel: environmentName == "Development"
						? LogEventLevel.Debug
						: LogEventLevel.Information
				)
				.WriteTo.File(
					path: Path.Combine(logDirectory, $"{filename}-.log"),
					outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} " +
									"[{Level:u3}] (ReqId: {RequestId}, " +
									"User: {UserId}|{Username}, Role: {Role}, " +
									"Machine: {MachineName}, Thread: {ThreadId}) " +
									"{Message:lj}{NewLine}{Exception}",
					rollingInterval: RollingInterval.Day,
					retainedFileCountLimit: 30, // Keep logs for 30 days
					shared: true,
					restrictedToMinimumLevel: LogEventLevel.Information
				)
				.WriteTo.Debug(restrictedToMinimumLevel: LogEventLevel.Debug)
				.CreateLogger();

			Log.Information("Logger initialized in {Environment} environment", environmentName);
		}
	}
}
