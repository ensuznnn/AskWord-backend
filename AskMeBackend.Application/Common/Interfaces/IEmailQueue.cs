using System.Threading.Channels;

namespace AskMeBackend.Application.Email
{
    public interface IEmailQueue
    {
        void Enqueue(EmailMessage message);
        ValueTask<EmailMessage> DequeueAsync(CancellationToken cancellationToken);
    }
}
