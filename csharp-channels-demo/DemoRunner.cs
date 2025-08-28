using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ChannelDemo
{
    public static class DemoRunner
    {
        public static async Task RunAsync(IHost host)
        {
            var service = host.Services.GetRequiredService<MessageService>();

            for (int i = 1; i <= 5; i++)
            {
                await service.EnqueueMessageAsync($"Message {i}");
                Console.WriteLine($"Enqueued: Message {i}");
            }

            Console.WriteLine("Press ENTER to exit...");
            Console.ReadLine();
        }
    }
}
