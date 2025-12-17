using Good.Luck.Message.Domain.DTOs;

namespace Good.Luck.Message.Domain
{
    public interface IMessageBussines
    {
        Task SendMessageAsync(RequestMessage message);
    }
}