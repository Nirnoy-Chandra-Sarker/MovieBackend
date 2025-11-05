namespace MovieBackend.Models
{
    public class TitleRating
    {
        public string TitleId { get; set; }
        public decimal? AverageRating { get; set; }
        public int? Votes { get; set; }

        // Navigation property
        public Title Title { get; set; }
    }
}
