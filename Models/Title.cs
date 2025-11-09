using System.Collections.Generic;

namespace MovieBackend.Models
{
    public class Title
    {
        public string TitleId { get; set; }
       // public string TitleTypeId { get; set; }
        public string PrimaryTitle { get; set; }
        public string OriginalTitle { get; set; }
        public string TitleTypeId { get; set; }


         public string? IsAdult { get; set; }
        // public string StartYear { get; set; }
        // public string EndYear { get; set; }
        // public int? RuntimeMinutes { get; set; }
        // public string Plot { get; set; }
        // public string Poster { get; set; }

        // // Navigation properties
        // public TitleType TitleType { get; set; }
        // public ICollection<Casting> Castings { get; set; }
        // public ICollection<Episode> EpisodesAsParent { get; set; }
        // public ICollection<Episode> EpisodesAsEpisode { get; set; }
        // public ICollection<PersonNotableTitle> PersonNotableTitles { get; set; }
        // public ICollection<RatingHistory> RatingHistories { get; set; }
        // public object Words { get; internal set; }
    }
}
