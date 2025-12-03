using VictorFrye.SecretSanta.Core;
using VictorFrye.SecretSanta.Extensions.ServiceDefaults;
using VictorFrye.SecretSanta.Seeder;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHostedService<SeedService>();

builder.Services.AddOpenTelemetry()
                .WithTracing(static tracing => tracing.AddSource(SeedService.ActivitySourceName));

builder.AddNpgsqlDbContext<SantaDbContext>("db");

var host = builder.Build();
await host.RunAsync();
