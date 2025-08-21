using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Librarys.Tables;
using SmartSearchAPI.Domains;
using System.Text.Json.Serialization;
using Librarys.Dtos;

namespace SmartSearchAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly SmartSearchDbcontext dbcontext;

        public ChatController(SmartSearchDbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpPost("PostQA")]
        public IActionResult PostQA([FromBody] ChatDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid chat data.");

            var chat = new Chat
            {
                Question = dto.Question,
                Answer = dto.Answer
            };

            dbcontext.chats.Add(chat);
            dbcontext.SaveChanges();

            // Return the DTO with the generated ID
            var result = new ChatDto
            {
                Id = chat.Id,
                Question = chat.Question,
                Answer = chat.Answer
            };

            return Ok(result);
        }

        [HttpGet("GetQA")]
        public IActionResult GetQA()
        {
            var qalist = dbcontext.chats.ToList();
            List<ChatDto> result = new List<ChatDto>();
            foreach (var item in qalist)
            {
                result.Add(new ChatDto()
                {
                    Id = item.Id,
                    Question = item.Question,
                    Answer = item.Answer
                });
            }
            return Ok(result);
        }
        [HttpGet("GetByQuestion")]
        public async Task<IActionResult> GetByQuestion([FromQuery] string question)
        {
            if (string.IsNullOrWhiteSpace(question))
                return BadRequest("Question is required.");

            var chat = await dbcontext.chats
                .FirstOrDefaultAsync(c => c.Question!.ToLower() == question.ToLower());

            if (chat == null)
                return NotFound("Chat not found.");

            return Ok(chat);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateChat(int id, [FromBody] ChatDto dto)
        {
            var chat = await dbcontext.chats.FindAsync(id);

            if (chat == null)
                return NotFound("Chat not found.");

            chat.Question = dto.Question;
            chat.Answer = dto.Answer;
            chat.Time = TimeOnly.FromDateTime(DateTime.Now); // Optional

            await dbcontext.SaveChangesAsync();
            return Ok(chat);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteChat(int id)
        {
            var chat = await dbcontext.chats.FindAsync(id);

            if (chat == null)
                return NotFound("Chat not found.");

            dbcontext.chats.Remove(chat);
            await dbcontext.SaveChangesAsync();
            return Ok("Deleted successfully.");
        }

    }
}
