namespace MovieBackend.Models
{
    public class Episode
    {
        public string TitleIdEpisode { get; set; }      // PK and FK to Title
        public string TitleIdParent { get; set; }       // FK to Title (parent)
        public int? SeasonNumber { get; set; }
        public int? EpisodeNumber { get; set; }

        // Navigation properties
        public Title TitleEpisode { get; set; }         // The episode title itself
        public Title TitleParent { get; set; }          // The parent series
    }
}
