using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NeMeS_OS.Core.Events;
using NeMeS_OS.Core.Modules;
using NeMeS_OS.Core.Services;
using NeMeS_OS.Host.Events;
using NeMeS_OS.Host.Modules;
using NeMeS_OS.Host.Services;

var builder = Host.CreateApplicationBuilder(args);

// Register core services
builder.Services.AddSingleton<IEventBus, EventBus>();
builder.Services.AddSingleton<IServiceRegistry, ServiceRegistry>();
builder.Services.AddSingleton<IModuleLoader, ModuleLoader>();
builder.Services.AddHostedService<ModuleHostService>();

var host = builder.Build();

var logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("NeMeS_OS starting...");

await host.RunAsync();
