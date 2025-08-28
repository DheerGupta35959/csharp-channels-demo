using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Channels;

namespace ChannelDemo
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            // Run the demo
            await DemoRunner.RunAsync(host);

            // Keep background services alive
            await host.RunAsync();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((_, services) =>
                {
                    // Register a bounded channel as a singleton
                    var channel = Channel.CreateBounded<string>(new BoundedChannelOptions(10)
                    {
                        FullMode = BoundedChannelFullMode.Wait
                    });
                    services.AddSingleton(channel);

                    // Register background processor and message service
                    services.AddHostedService<MessageProcessor>();
                    services.AddSingleton<MessageService>();
                });
    }
}
