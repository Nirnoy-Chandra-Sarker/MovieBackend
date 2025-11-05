namespace MovieBackend.Models
{
    public class TitleGenre
    {
        public string TitleId { get; set; }
        public string GenreId { get; set; }

        // Navigation properties
        public Title Title { get; set; }
        public Genre Genre { get; set; }
    }
}
