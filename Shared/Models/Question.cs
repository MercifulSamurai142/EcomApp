using Supabase.Postgrest.Models;
using System;

namespace EcomApp.Shared.Models
{
    public class Question
    {
        public Guid Id { get; set; }
        public string QuestionText { get; set; } = null!;
        public string OptionA { get; set; } = null!;
        public string OptionB { get; set; } = null!;
        public string OptionC { get; set; } = null!;
        public string OptionD { get; set; } = null!;
        public string CorrectOption { get; set; } = null!;
    }
}
