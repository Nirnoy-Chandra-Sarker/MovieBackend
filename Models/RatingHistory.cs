using System;

namespace MovieBackend.Models
{
    public class RatingHistory
    {
                public int id { get; set; }

        public int RatingId { get; set; }
        public string Username { get; set; }
        public string TitleId { get; set; }
        public int Rating { get; set; }
        public DateTime? RateTime { get; set; }

        // Navigation properties
        public User User { get; set; }
        public Title Title { get; set; }
    }
}
