namespace backendForUrlSite.Models.Entities
{
    public class AboutPage
    {
        public int Id { get; set; }
        public string Content { get; set; } = null!;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public string UpdatedByUserId { get; set; } = null!;
    }
}
