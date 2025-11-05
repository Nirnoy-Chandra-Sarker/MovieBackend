namespace MovieBackend.Models
{
    public class PersonTitlesRating
    {
        public string PersonId { get; set; }
        public decimal? AverageRating { get; set; }
        public int? Votes { get; set; }

        // Navigation property
        public Person Person { get; set; }
    }
}
