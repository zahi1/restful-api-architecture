namespace GasPressure
{
    using System.Net;
    using System.Reflection;
    using System.Text.Json.Serialization;
    using NLog;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Server class for the GasPressure project.
    /// </summary>
    public class Server
    {
        /// <summary>
        /// Logger for this class.
        /// </summary>
        private readonly Logger log = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// Configures the logging subsystem.
        /// </summary>
        private void ConfigureLogging()
        {
            var config = new NLog.Config.LoggingConfiguration();

            var console = new NLog.Targets.ConsoleTarget("console")
            {
                Layout = @"${date:format=HH\:mm\:ss}|${level}| ${message} ${exception}"
            };
            config.AddTarget(console);
            config.AddRuleForAllLevels(console);

            LogManager.Configuration = config;
        }

        /// <summary>
        /// Program entry point.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        public static void Main(string[] args)
        {
            var server = new Server();
            server.Run(args);
        }

        /// <summary>
        /// Program body.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        private void Run(string[] args)
        {
            // Configure logging
            ConfigureLogging();

            // Log server startup
            log.Info("Gas Pressure Server is about to start");

            // Start the server
            StartServer(args);
        }

        /// <summary>
        /// Starts the integrated server.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        private void StartServer(string[] args)
        {
            // Create web app builder
            var builder = WebApplication.CreateBuilder(args);

            // Configure server to listen on port 5000
            builder.WebHost.ConfigureKestrel(opts =>
            {
                opts.Listen(IPAddress.Loopback, 5000);
            });

            // Add and configure Swagger for API documentation (available at http://127.0.0.1:5000/swagger/)
            builder.Services.AddSwaggerGen(opts =>
            {
                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                opts.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
            });

            // Enable API controllers and configure JSON serialization settings
            builder.Services
                .AddControllers()
                .AddJsonOptions(opts =>
                {
                    opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

            // Set up CORS to allow all origins, methods, and headers
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("allowAll", policy =>
                {
                    policy.AllowAnyOrigin();
                    policy.AllowAnyMethod();
                    policy.AllowAnyHeader();
                });
            });

            // Add the GasPressureLogic service as a singleton
            builder.Services.AddSingleton<GasPressureLogic>();

            // Build the application
            var app = builder.Build();

            // Enable CORS policy
            app.UseCors("allowAll");

            // Enable Swagger documentation
            app.UseSwagger();
            app.UseSwaggerUI();

            // Configure request routing
            app.UseRouting();

            // Define controller routes
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller}/{action=Index}/{id?}"
            );

            // Run the server
            app.Run();
        }
    }
}
