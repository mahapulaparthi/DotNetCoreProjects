using NLog;
using NLog.Web;
using BosApi.ServiceLayer.Services.Validatiors;

namespace BosApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Configure NLog
            var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
            try
            {
                logger.Info("Starting application");

                var builder = WebApplication.CreateBuilder(args);

                // Add services to the container
                builder.Services.AddControllers();

                // Add Swagger for API documentation
                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen();
                builder.Services.AddTransient<AccountValidator>();

                // Configure NLog for Dependency Injection
                builder.Logging.ClearProviders(); // Removes default logging providers
                builder.Host.UseNLog(); // Add NLog as the logging provider

                // Build the application
                var app = builder.Build();

                // Configure the HTTP request pipeline
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseHttpsRedirection();

                app.UseRouting();
                app.UseAuthorization();

                app.MapControllers();

                // Run the application
                app.Run();
            }
            catch (Exception ex)
            {
                // Log any exception during startup
                logger.Error(ex, "Application failed to start.");
                throw;
            }
            finally
            {
                // Ensure to shutdown NLog gracefully
                LogManager.Shutdown();
            }
        }
    }
}
