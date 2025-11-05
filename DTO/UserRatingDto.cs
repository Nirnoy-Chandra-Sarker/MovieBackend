// In DTOs/UserRatingDto.cs
namespace MovieBackend.DTOs
{
    public class UserRatingDto
    {
        public string TitleId { get; set; }
        public string? MovieTitle { get; set; }
        public int RatingValue { get; set; }
        public string MovieUrl { get; set; }
    }
}