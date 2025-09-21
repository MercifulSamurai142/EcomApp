using EcomApp.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Supabase;
using System;
using System.Threading.Tasks;

namespace EcomApp.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResponsesController : ControllerBase
    {
        private readonly Supabase.Client _supabase;

        public ResponsesController(Supabase.Client supabase)
        {
            _supabase = supabase;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitResponse([FromBody] Response response)
        {
            try
            {
                // Fetch the correct option from Supabase
                var questionResponse = await _supabase.From<Question>()
                    .Where(q => q.Id == response.QuestionId)
                    .Get();

                var question = questionResponse.Models.FirstOrDefault();
                if (question == null)
                    return NotFound(new { message = "Question not found." });

                // Set correctness
                response.IsCorrect = question.CorrectOption.Equals(response.SelectedOption, StringComparison.OrdinalIgnoreCase);
                response.CreatedAt = DateTime.UtcNow;

                // Insert into Supabase
                await _supabase.From<Response>().Insert(response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
