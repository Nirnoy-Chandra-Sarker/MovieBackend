using System.Collections.Generic;

namespace MovieBackend.Models
{
    public class Casting
    {
        public string TitleId { get; set; }
        public int Ordering { get; set; }
        public string PersonId { get; set; }
        public string Category { get; set; }
        public string Job { get; set; }
        public string CharacterName { get; set; }

        // Navigation properties
        public Title Title { get; set; }
        public Person Person { get; set; }
        public Profession Profession { get; set; }
    }
}
