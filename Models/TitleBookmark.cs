namespace MovieBackend.Models
{
    public class TitleBookmark
    {
                public int id { get; set; }

        public string Username { get; set; }
        public string TitleId { get; set; }

        // Navigation properties
        public User User { get; set; }
        public Title Title { get; set; }
    }
}
