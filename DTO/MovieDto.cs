namespace MovieBackend.DTOs
{
    public class MovieDto
    {
        public string TitleId { get; set; }  // Adjusted to match the movie ID
        public string PrimaryTitle { get; set; }
        public string OriginalTitle { get; set; }
        public string TitleTypeId { get; set; }  // If you need the type, add it
        public string IsAdult { get; set; }  // Adjusted based on your movie model's data
        public string Url { get; set; }  // URL to link to the movie resource
    }
}