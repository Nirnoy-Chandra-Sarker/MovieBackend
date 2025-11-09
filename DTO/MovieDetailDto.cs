namespace MovieBackend.DTOs
{
    public class MovieDetailDto
    {
        
        public string? Title { get; set; } 
        public string Url { get; set; } 
        
        public string? OriginalTitle { get; set; } 
        public string? IsAdult { get; set; } 
        public int? Year { get; set; } 
        public int? EndYear { get; set; } 
        public int? RuntimeMinutes { get; set; }

        public List<string> Genres { get; set; }
        public List<ActorDto> Cast { get; set; }
    }
}