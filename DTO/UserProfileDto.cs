namespace MovieBackend.DTOs
{
    public class UserProfileDto
    {
        public string Username { get; set; }
        
        // Lists of things the user has done
        public List<MovieDto> TitleBookmarks { get; set; }
        public List<ActorDto> PersonBookmarks { get; set; }
        public List<UserRatingDto> Ratings { get; set; }
        // public List<SearchHistoryDto> SearchHistory { get; set; }
    }
}