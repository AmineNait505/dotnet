namespace Misty.Models
{
    public class Artist
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Bio { get; set; }

        public ICollection<Album>? Albums { get; set; }
    }
}
