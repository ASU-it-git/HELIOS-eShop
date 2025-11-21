using System.Reflection;
using System.Text;
using DF.Helios.HelperAPI.Services;
using DF.Helios.HelperAPI.Settings;
using Microsoft.IdentityModel.Tokens;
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

var key = Encoding.UTF8.GetBytes("AsetaDF-4c23a2a9-7187-449a-8115-b87c09f16656");

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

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

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();
app.MapControllers();

app.Logger.LogInformation("Registered endpoints:");
foreach (var e in app.Services.GetRequiredService<EndpointDataSource>().Endpoints)
    app.Logger.LogInformation($"  {e.DisplayName}");

app.Run();

