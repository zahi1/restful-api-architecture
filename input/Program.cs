namespace InputNamespace;
using System.Net.Http;
using NLog;


/// <summary>
/// Client for managing gas pressure.
/// </summary>
class Client
{
    /// <summary>
    /// Logger for this class.
    /// </summary>
    private Logger mLog = LogManager.GetCurrentClassLogger();

    /// <summary>
    /// Random number generator for simulating mass changes.
    /// </summary>
    private Random rnd = new Random();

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
    /// Program body.
    /// </summary>
    private void Run()
    {
        // Configure logging
        ConfigureLogging();

        // Run everything in a loop to recover from connection errors
        while (true)
        {
            try
            {
                // Connect to the server and get the service client proxy
                var gasClient = new InputClient("http://127.0.0.1:5000", new HttpClient());
                while (true)
                {
                    // Check if the container is destroyed
                    if (gasClient.IsContainerDestroyed())
                    {
                        mLog.Warn("Container is destroyed. Stopping further operations.");
                        break;
                    }

                    // Get the current pressure
                    double currentPressure = gasClient.GetPressure();
                    mLog.Info($"Current pressure: {currentPressure}");

                    // Check if pressure is below threshold and add mass if necessary
                    if (currentPressure < 100)
                    {
                        int massToAdd = rnd.Next(1, 5);
                        gasClient.IncreaseMass(massToAdd);
                        mLog.Info($"Added {massToAdd} units of mass.");
                    }
                    else
                    {
                        mLog.Info("Pressure is above threshold, no mass added.");
                    }

                    // Wait before checking again
                    Thread.Sleep(2000 + rnd.Next(1500));
                }
            }
            catch (Exception e)
            {
                // Log any exceptions to the console
                mLog.Warn(e, "Unhandled exception caught. Will restart main loop.");

                // Prevent console spamming
                Thread.Sleep(2000);
            }
        }
    }

    /// <summary>
    /// Program entry point.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    static void Main(string[] args)
    {
        var self = new Client();
        self.Run();
    }
}
