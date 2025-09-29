using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Basket.Basket.Features.Processors
{
    public class OutboxProcessor(IServiceProvider serviceProvider, IBus bus, ILogger<OutboxProcessor> logger) 
        : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = serviceProvider.CreateScope();

                    var dbContext = scope.ServiceProvider.GetRequiredService<BasketDbContext>();

                    var outboxMessages = dbContext.OutboxMessages
                        .Where(m => m.ProcessedOn == null)
                        .ToList();

                    foreach (var message in outboxMessages)
                    {
                        var eventType = Type.GetType(message.Type);
                        if (eventType is null)
                        {
                            logger.LogWarning("Event type {EventType} not found", message.Type);
                            continue;
                        }

                        var eventMessage = JsonSerializer.Deserialize(message.Content, eventType!);
                        if (eventMessage is null)
                        {
                            logger.LogWarning("Event message could not be deserialized for type {EventType}", message.Type);
                            continue;
                        }

                        await bus.Publish(eventMessage, stoppingToken);
                        message.ProcessedOn = DateTime.UtcNow;

                        logger.LogInformation("Processed outbox messages with {messageId}", message.Id);

                    }

                    await dbContext.SaveChangesAsync(stoppingToken);

                   
                }
                catch(Exception ex)
                {
                    logger.LogError("Error Processing outbox Message {error}",ex);
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
