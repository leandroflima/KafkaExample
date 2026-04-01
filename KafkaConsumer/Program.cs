using Confluent.Kafka;

var config = new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "csharp-group",
    AutoOffsetReset = AutoOffsetReset.Earliest
};

using (var consumer = new ConsumerBuilder<Ignore, string>(config).Build())
{
    consumer.Subscribe("my-topic");

    while (true)
    {
        var result = consumer.Consume();
        
        Console.WriteLine($"Consumed: {result.Message.Value}");
        // Optional: consumer.Commit(result);
    }
}
