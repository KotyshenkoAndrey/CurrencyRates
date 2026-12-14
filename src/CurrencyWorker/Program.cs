using System.Text;
using CurrencyRates.Persistence;
using CurrencyWorker;
using CurrencyWorker.Cbr;
using Microsoft.EntityFrameworkCore;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default is required.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.Configure<CbrOptions>(builder.Configuration.GetSection(CbrOptions.SectionName));

var cbrUrl = builder.Configuration[$"{CbrOptions.SectionName}:Url"]
             ?? "https://www.cbr.ru/scripts/XML_daily.asp";

builder.Services.AddHttpClient<CbrClient>(client =>
{
    client.BaseAddress = new Uri(cbrUrl);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("CurrencyRatesWorker/1.0");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddScoped<CurrencyRateSynchronizer>();
builder.Services.AddHostedService<CurrencySyncBackgroundService>();

var host = builder.Build();
await host.RunAsync();
