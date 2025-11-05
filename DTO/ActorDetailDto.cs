// In DTOs/ActorDetailDto.cs
namespace MovieBackend.DTOs
{
    public class ActorDetailDto
    {
        public string? Name { get; set; }
        public string Url { get; set; }
        public string? BirthYear { get; set; }
        public string? DeathYear { get; set; }
        
        public List<MovieDto> KnownForMovies { get; set; }
    }
}