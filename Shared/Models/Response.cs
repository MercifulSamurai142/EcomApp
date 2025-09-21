using Supabase.Postgrest.Models;
using System;

namespace EcomApp.Shared.Models
{
    public class Response
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid QuestionId { get; set; }
        public string SelectedOption { get; set; } = null!;
        public bool IsCorrect { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
