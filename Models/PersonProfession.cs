namespace MovieBackend.Models
{
    public class PersonProfession
    {
        public string PersonId { get; set; }
        public string ProfessionId { get; set; }

        // Navigation properties
        public Person Person { get; set; }
        public Profession Profession { get; set; }
    }
}
