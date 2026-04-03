//using HttpResilienceDemo.ResilientApi.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Polly;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var unreliableWeatherApiBaseAddress = new Uri(builder.Configuration["UnreliableWeatherApi:BaseAddress"]!);

builder.Services.AddHttpClient("UnreliableWeatherApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["UnreliableWeatherApi:BaseAddress"]!);
})
.AddResilienceHandler("exponential-retry", pipelineBuilder =>
{
    pipelineBuilder.AddRetry(new HttpRetryStrategyOptions
    {
        MaxRetryAttempts = 5,
        Delay = TimeSpan.FromSeconds(1),
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true,
        OnRetry = args =>
        {
            Console.WriteLine($"Retry attempt {args.AttemptNumber + 1} after {args.RetryDelay.TotalSeconds:F1}s delay. Status: {args.Outcome.Result?.StatusCode}");
            return default;
        }
    });
});

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
