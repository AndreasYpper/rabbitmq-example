using MQTTnet;

var factory = new MqttClientFactory();
var client = factory.CreateMqttClient();

var options = new MqttClientOptionsBuilder()
    .WithTcpServer("localhost", 1884)
    .WithCredentials("demo@/mqtt-b", "demo")
    .Build();

client.ApplicationMessageReceivedAsync += e =>
{
    Console.WriteLine(
        $"[MQTT-B] Received: {e.ApplicationMessage.Topic} -> {e.ApplicationMessage.ConvertPayloadToString()}"
    );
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
            .WithPayload($"Hello from MQTT-B {DateTime.Now:T}")
            .Build();

        await client.PublishAsync(message);
        await Task.Delay(3000);
    }
});

Console.WriteLine("Connected to MQTT vhost /mqtt-b");
Console.ReadLine();