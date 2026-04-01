using Confluent.Kafka;
using System;
using System.Threading.Tasks;

// Configure producer and send messages
var config = new ProducerConfig { BootstrapServers = "localhost:9092" };

using (var producer = new ProducerBuilder<string, string>(config).Build())
{
    var key = Guid.NewGuid();

    var message = new Message<string, string> 
    { 
        Key = key.ToString(), 
        Value = $"hello kafka {DateTime.Now:dd/MM/yyyy HH:mm:ss}" 
    };

    var result = await producer.ProduceAsync("my-topic", message);

    Console.WriteLine($"Delivered to: {result.TopicPartitionOffset}");

    producer.Flush(TimeSpan.FromSeconds(10)); //
}
