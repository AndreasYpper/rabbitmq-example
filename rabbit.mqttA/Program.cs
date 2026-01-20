using MQTTnet;

var factory = new MqttClientFactory();
using var client = factory.CreateMqttClient();

var options = new MqttClientOptionsBuilder()
    .WithTcpServer("localhost", 1883)
    .WithCredentials("demo@/mqtt-a", "demo")
    .Build();

client.ApplicationMessageReceivedAsync += e =>
{
    Console.WriteLine($"[MQTT-A] Received: {e.ApplicationMessage.Topic} -> {e.ApplicationMessage.ConvertPayloadToString()}");
    return Task.CompletedTask;
};

await client.ConnectAsync(options);

await client.SubscribeAsync("demo/topic");

_ = Task.Run(async () =>
{
    while (true)
    {
        var message = new MqttApplicationMessageBuilder()
            .WithTopic("demo/topic")
            .WithPayload($"Hello from MQTT-A {DateTime.Now:T}")
            .Build();

        await client.PublishAsync(message);
        await Task.Delay(3000);
    }
});

Console.WriteLine("Connected to MQTT vhost /mqtt-a");
Console.ReadLine();