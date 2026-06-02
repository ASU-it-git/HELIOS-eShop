using DF.Helios.Integration.Services;
using DF.Helios.Integration.Settings;
using DF.Helios.JHZ.Automaton;
using DF.Helios.JHZ.Automaton.BO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("DF", Serilog.Events.LogEventLevel.Debug)
    .WriteTo.Console()
    .WriteTo.File(
        path: Path.Combine(AppContext.BaseDirectory, "logs", "automaton-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14)
    .CreateLogger();

try
{
    IHost host = Host.CreateDefaultBuilder(args)
        .UseWindowsService()
        .UseSerilog()
        .ConfigureServices((context, services) =>
        {
            services.Configure<HeliosApiSettings>(context.Configuration.GetSection("HeliosApiSettings"));
            services.Configure<SharePointSettings>(context.Configuration.GetSection("SharePointSettings"));
            services.Configure<AutomatonSettings>(context.Configuration.GetSection("AutomatonSettings"));

            services.AddSingleton<HeliosRestApiClientService>(sp =>
            {
                var settings = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<HeliosApiSettings>>().Value;
                var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<HeliosRestApiClientService>>();
                return new HeliosRestApiClientService(settings, logger);
            });

            services.AddHostedService<Worker>();
        })
        .Build();

    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Service terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}
