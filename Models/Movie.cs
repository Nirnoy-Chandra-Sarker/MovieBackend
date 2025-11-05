using System.ComponentModel.DataAnnotations;

namespace MovieBackend.Models
{
    public class Movie
    {
        [Key]
        public string title_id { get; set; } 
        
        public string? title_type_id { get; set; }
        public string? primary_title { get; set; } 
        public string? original_title { get; set; } 
        public bool? is_adult { get; set; } 
        public int? start_year { get; set; }
        public int? end_year { get; set; } 
        public int? runtime_minutes { get; set; } 
    }
}