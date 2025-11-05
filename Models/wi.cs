namespace MovieBackend.Models
{
    public class Wi
    {
        public string TitleId { get; set; }
        public string Word { get; set; }
        public char Field { get; set; }
        public string Lexeme { get; set; }

        // Navigation property
        public Title Title { get; set; }
    }
}
