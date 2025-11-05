namespace MovieBackend.Models
{
    public class PersonNotableTitle
    {
        public string PersonId { get; set; }
        public string TitleId { get; set; }

        // Navigation properties
        public Person Person { get; set; }
        public Title Title { get; set; }
    }
}
