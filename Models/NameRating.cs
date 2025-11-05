namespace MovieBackend.Models
{
    public class NameRatings
    {
        public string PersonId { get; set; }
        public decimal? AvgRating { get; set; }

        // Navigation property
        public Person Person { get; set; }
    }
}
