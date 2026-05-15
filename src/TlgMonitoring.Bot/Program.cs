using TlgMonitoring.Application;
using TlgMonitoring.Bot.Services;
using TlgMonitoring.Infrastructure;
using TlgMonitoring.Infrastructure.Configuration;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<BotOptions>(
    builder.Configuration.GetSection(BotOptions.SectionName));

builder.Services
    .AddApplication()
    .AddInfrastructure()
    .AddHostedService<TelegramPollingService>();

var host = builder.Build();
host.Run();
