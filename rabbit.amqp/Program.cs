using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

const string VHost = "/amqp";

var factory = new ConnectionFactory
{
  HostName  = "localhost",
  Port = 5673,
  VirtualHost = VHost,
  UserName = "demo",
  Password = "demo"
};

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.ExchangeDeclareAsync("demo.exchange", ExchangeType.Fanout);
await channel.QueueDeclareAsync("demo.queue", durable: false, exclusive: false, autoDelete: true);
await channel.QueueBindAsync("demo.queue", "demo.exchange", "");

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += (_, @event) =>
{
  var msg = Encoding.UTF8.GetString(@event.Body.ToArray());
  Console.WriteLine($"[AMQP {VHost}] Received: {msg}");
  return Task.CompletedTask;
};

await channel.BasicConsumeAsync("demo.queue", autoAck: true, consumer);

_ = Task.Run(async () =>
{
  while (true)
  {
    var body = Encoding.UTF8.GetBytes($"Hello from AMQP {DateTime.Now:T}");
    await channel.BasicPublishAsync(
      exchange: "demo.exchange",
      routingKey: "",
      mandatory: false,
      body: body
    );    await Task.Delay(3000);
  }
});

Console.WriteLine($"Connected to AMQP vhost {VHost}");
Console.ReadLine();
