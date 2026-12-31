
using System.Text;
using System.Text.Json;
using FoundryERP.Contracts.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BusinessService.Infrastructure.Messaging;

public class TenantRegisteredConsumer
{
    private readonly RabbitMqConnection _rabbitMqConnection;

    public TenantRegisteredConsumer(
        RabbitMqConnection rabbitMqConnection)
    {
        _rabbitMqConnection = rabbitMqConnection;
    }

    public async Task StartAsync(
        CancellationToken cancellationToken = default)
    {
        var connection =
            await _rabbitMqConnection.GetConnectionAsync();

        var channel =
            await connection.CreateChannelAsync(
                cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(
            exchange: "foundry.events",
            type: ExchangeType.Topic,
            durable: true,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            queue: "business.tenant.registered",
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: "business.tenant.registered",
            exchange: "foundry.events",
            routingKey: "tenant.registered",
            cancellationToken: cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

                var tenantEvent =
                    JsonSerializer.Deserialize<TenantRegisteredEvent>(json);

                if (tenantEvent == null)
                {
                    await channel.BasicNackAsync(
                        eventArgs.DeliveryTag,
                        multiple: false,
                        requeue: false);

                    return;
                }

                Console.WriteLine(
                    $"Tenant Registered: {tenantEvent.CompanyName}");


                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Tenant event processing failed: {ex.Message}");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "business.tenant.registered",
            autoAck: false,
            consumer: consumer,
            cancellationToken: cancellationToken);
    }
}
