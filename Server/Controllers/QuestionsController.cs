using EcomApp.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Supabase;
using System;
using System.Threading.Tasks;

namespace EcomApp.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionsController : ControllerBase
    {
        private readonly Supabase.Client _supabase;

        public QuestionsController(Supabase.Client supabase)
        {
            _supabase = supabase;
        }

        [HttpGet]
        public async Task<IActionResult> GetQuestions()
        {
            try
            {
                var response = await _supabase.From<Question>().Get();
                return Ok(response.Models);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
