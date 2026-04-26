using AskMeBackend.Application.Email;
using System.Threading.Channels;

namespace AskMeBackend.Infrastructure.Email
{
    public class EmailQueue : IEmailQueue
    {
        private readonly Channel<EmailMessage> _channel;

        public EmailQueue()
        {
            _channel = Channel.CreateUnbounded<EmailMessage>();
        }

        public void Enqueue(EmailMessage message)
        {
            _channel.Writer.TryWrite(message);
        }

        public async ValueTask<EmailMessage> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _channel.Reader.ReadAsync(cancellationToken);
        }
    }
}