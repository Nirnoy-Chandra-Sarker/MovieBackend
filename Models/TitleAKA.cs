namespace MovieBackend.Models
{
    public class TitleAka
    {
        public string TitleId { get; set; }
        public int? Ordering { get; set; }
        public string Title { get; set; }
        public string Region { get; set; }
        public string Language { get; set; }
        public string TitleDescription { get; set; }
        public bool? IsOriginalTitle { get; set; }

        // Navigation property
        public Title TitleNavigation { get; set; }
    }
}
