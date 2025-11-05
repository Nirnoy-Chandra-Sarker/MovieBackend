namespace MovieBackend.Models
{
    public class PersonBookmark
    {
        public string Username { get; set; }
        public string PersonId { get; set; }

        // Navigation properties
        public User User { get; set; }
        public Person Person { get; set; }
    }
}
