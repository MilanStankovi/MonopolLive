using System.Text.Json;
using Microsoft.Extensions.Logging;
using MonopolLive.Application.Interfaces;
using MonopolLive.Domain.Events;
using RabbitMQ.Client;
 
namespace MonopolLive.Infrastructure.Messaging;
 
// Objavljuje događaje partije na RabbitMQ. Ko ih prima, server ne zna.
public class EventBus(string uri, ILogger<EventBus> logger) : IEventBus, IAsyncDisposable
{
    private const string Exchange = "game.events";
    private const string ChatExchange = "chat";
 
    private IConnection? _connection;
 
    // Poziva se jednom, pri pokretanju servera.
    public async Task ConnectAsync()
    {
        var factory = new ConnectionFactory { Uri = new Uri(uri) };
        _connection = await factory.CreateConnectionAsync();
 
        await using var channel = await _connection.CreateChannelAsync();
        await channel.ExchangeDeclareAsync(Exchange, ExchangeType.Topic, durable: true);
        await channel.ExchangeDeclareAsync(ChatExchange, ExchangeType.Topic, durable: true);
    }
 
    public async Task PublishAsync(IReadOnlyList<GameEvent> events)
    {
        try
        {
            await using var channel = await _connection!.CreateChannelAsync();
            foreach (var gameEvent in events)
            {
                var body = JsonSerializer.SerializeToUtf8Bytes(gameEvent, JsonSerializerOptions.Web);
                await channel.BasicPublishAsync(Exchange, $"game.{gameEvent.GameId}", body);
            }
        }
        catch (Exception exception)
        {
            // Potez je već sačuvan u bazi, pa prekid veze sa brokerom ne sme da ga poništi.
            logger.LogError(exception, "Događaji nisu poslati na RabbitMQ.");
        }
    }
 
    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();
    }
}
 