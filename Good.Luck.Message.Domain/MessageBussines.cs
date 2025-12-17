using System.Net.Http.Headers;
using System.Text.Json;
using Good.Luck.Message.Domain.Configuration;
using Good.Luck.Message.Domain.DTOs;
using Microsoft.Extensions.Options;

namespace Good.Luck.Message.Domain
{
    public class MessageBussines : IMessageBussines
    {
        private readonly SendMessages _sendMessages;

        public MessageBussines(IOptionsSnapshot<SendMessages> sendMessages)
        {
            _sendMessages = sendMessages.Value;
        }
        public async Task SendMessageAsync(RequestMessage data)
        {
            var token = _sendMessages.token;
            var auth = new AuthenticationHeaderValue("Bearer", token);
            var url = _sendMessages.url;
          
            var request_mesage = new
            {
                messaging_product = "whatsapp",
                to = data.Phone,
                type = "template",
                template = new
                {
                    name = "Hola, buen dia Somos el soporte de Good Luck En que podemos ayudarte?",
                    language = new
                    {
                        code = "en_US"
                    }
                }
            };
            
            var send = await RequestAsync(HttpMethod.Post, request_mesage, url, auth);
            
            if (!send.IsSuccessStatusCode)
            {
                throw new Exception("Error sending message");
            }
        }

        private async Task<HttpResponseMessage> RequestAsync(HttpMethod method, object content, string url, AuthenticationHeaderValue auth)
        {
            HttpResponseMessage r;
            var client = new HttpClient();

            using (var request = new HttpRequestMessage(method, url))
            {
                request.Headers.Add("Accept", "application/json");

                var s = new StringContent(JsonSerializer.Serialize(content), System.Text.Encoding.UTF8, "application/json");

                request.Content = s;

                request.Headers.Authorization = auth;

                r = await client.SendAsync(request);
            }

            return r;
        }
    }
}