using Microsoft.Extensions.Hosting;
using System.Threading.Channels;

namespace ChannelDemo
{
    public class MessageProcessor : BackgroundService
    {
        private readonly Channel<string> _channel;

        public MessageProcessor(Channel<string> channel)
        {
            _channel = channel;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var msg in _channel.Reader.ReadAllAsync(stoppingToken))
            {
                Console.WriteLine($"Processing: {msg}");
                await Task.Delay(500, stoppingToken); // simulate work
            }
        }
    }
}
