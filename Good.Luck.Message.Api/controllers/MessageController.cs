using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Good.Luck.Message.Domain;
using Good.Luck.Message.Domain.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Good.Luck.Message.Api.controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessageController : ControllerBase
    {
        private readonly IMessageBussines _messageBussines;

        public MessageController(IMessageBussines messageBussines)
        {
            _messageBussines = messageBussines;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(RequestMessage message)
        {
            try
            {
                await _messageBussines.SendMessageAsync(message);
                return Ok("Message sent successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}