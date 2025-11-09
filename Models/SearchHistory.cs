using System;

namespace MovieBackend.Models
{
    public class SearchHistory
    {
                public int id { get; set; }

        public int SearchId { get; set; }            // Primary key
        public string Username { get; set; }         // FK to User
        public DateTime? Timestamp { get; set; }     // Default now()
        public string Query { get; set; }            // Search text

        // Navigation property
        public User User { get; set; }
    }
}
