namespace backendForUrlSite.Models.Entities
{
    public class ShortUrl
    {
        public int Id { get; set; }
        public string OriginalUrl { get; set; } = null!;
        public string ShortCode { get; set; } = null!;
        public int CreatedByUserId { get; set; }
        public AppUser CreatedByUser { get; set; } = null!;
        public int ClickCount { get; set; } = 0;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

}
