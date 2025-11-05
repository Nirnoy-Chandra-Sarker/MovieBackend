namespace MovieBackend.Models
{
    public class TitleContext
    {
        public string TitleId { get; set; }
        public string ContextId { get; set; }

        // Navigation properties
        public Title Title { get; set; }
        public Context Context { get; set; }
    }
}
