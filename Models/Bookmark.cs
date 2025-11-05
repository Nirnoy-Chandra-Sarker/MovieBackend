using MovieBackend.Models;

namespace MovieBackend.Models
{
        public class Bookmark
    {
        public string title_id { get; set; }
        public string username { get; set; }
        public virtual Movie Movie { get; set; }
        public virtual User User { get; set; }
    }
}