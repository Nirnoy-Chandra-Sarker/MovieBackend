using System.Collections.Generic;

namespace MovieBackend.Models
{
    public class Profession
    {
        public string ProfessionId { get; set; }

        // Navigation property
        public ICollection<PersonProfession> PersonProfessions { get; set; } = new List<PersonProfession>();
        public ICollection<Casting> Castings { get; set; } = new List<Casting>();
    }
}
