using System.Reflection;
using DF.Helios.HelperAPI.Services;
using DF.Helios.HelperAPI.Settings;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information() 
    .Enrich.FromLogContext()   
    .WriteTo.Console()         
    .WriteTo.File(@"C:\inetpub\wwwroot\DF.Helios.API\logs\app-.log",
                  rollingInterval: RollingInterval.Day,
                  retainedFileCountLimit: 30,
                  outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();


builder.Host.UseSerilog();

builder.Host.UseWindowsService();

// builder.WebHost
//     .UseKestrel((context, options) =>
//     {        
//         options.Configure(context.Configuration.GetSection("Kestrel"));
//     })    
//     .UseUrls("http://0.0.0.0:8890");


builder.Services.Configure<HeliosApiSettings>(
    builder.Configuration.GetSection("HeliosApiSettings")
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});
builder.Services.AddControllers();

builder.Services.AddSingleton<HeliosRestApiClientService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();
app.MapControllers();

app.Logger.LogInformation("Registered endpoints:");
foreach (var e in app.Services.GetRequiredService<EndpointDataSource>().Endpoints)
    app.Logger.LogInformation($"  {e.DisplayName}");

app.Run();

