namespace MovieBackend.Models
{
    public class Actor
    {
        public string person_id { get; set; }     // IMDB person ID
        public string? name { get; set; }
        public string? birth_year { get; set; }
        public string? death_year { get; set; }

    }
}
