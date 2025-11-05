using System.Collections.Generic;

namespace MovieBackend.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        // Navigation properties
        public ICollection<TitleBookmark> TitleBookmarks { get; set; }
        public ICollection<PersonBookmark> PersonBookmarks { get; set; }
        public ICollection<RatingHistory> RatingHistories { get; set; }
        public ICollection<SearchHistory> SearchHistories { get; set; }
    }
}
