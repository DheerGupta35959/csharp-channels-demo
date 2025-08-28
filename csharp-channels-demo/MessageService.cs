using System.Threading.Channels;
using System.Threading.Tasks;

namespace ChannelDemo
{
    public class MessageService
    {
        private readonly Channel<string> _channel;

        public MessageService(Channel<string> channel)
        {
            _channel = channel;
        }

        public async Task EnqueueMessageAsync(string message)
        {
            await _channel.Writer.WriteAsync(message);
        }
    }
}
