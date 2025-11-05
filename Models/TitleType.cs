using System.Collections.Generic;

namespace MovieBackend.Models
{
    public class TitleType
    {
        public string TitleTypeId { get; set; }

        // Navigation property
        public ICollection<Title> Titles { get; set; }
    }
}
