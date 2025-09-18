namespace backendForUrlSite.Models.DTOs
{
    public class UrlDto
    {
        public int Id { get; set; }
        public string ShortCode { get; set; } = null!;
        public string OriginalUrl { get; set; } = null!;
        public int ClickCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
