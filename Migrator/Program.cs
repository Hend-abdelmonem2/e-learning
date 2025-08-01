using DbUp;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;
using System.Reflection;

namespace Migrator
{
	internal class Program
	{
		static int Main(string[] args)
		{
			var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

			ConfigurationLog.AddConfigurationLog(
				filename: Assembly.GetExecutingAssembly().GetName().Name,
				environmentName: environmentName
			);


			try
			{
				Log.Information("Starting migration...");


				var configuration = new ConfigurationBuilder()
			    .SetBasePath(AppContext.BaseDirectory)
			    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
			    .Build();

				
				var connectionString = configuration.GetConnectionString("constr");


				var upgrader = DeployChanges.To
					.SqlDatabase(connectionString)
					.WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
					.LogTo(new SerilogUpgradeLog(Log.Logger)) 
					.Build();

				var result = upgrader.PerformUpgrade();

				if (!result.Successful)
				{
					Log.Error(result.Error, "Migration failed");
					return -1;
				}

				Log.Information("Migration completed successfully.");
				return 0;
			}
			catch (Exception ex)
			{
				Log.Fatal(ex, "An unexpected error occurred during migration.");
				return -2;
			}
			finally
			{
				Log.CloseAndFlush();
			}
		}
	}
}

