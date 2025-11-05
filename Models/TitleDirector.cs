namespace MovieBackend.Models
{
    public class TitleDirector
    {
        public string TitleId { get; set; }
        public string PersonId { get; set; }

        // Navigation properties
        public Title Title { get; set; }
        public Person Person { get; set; }
    }
}
