namespace backendForUrlSite.Models.Entities
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool IsAdmin { get; set; } = false;

        public ICollection<ShortUrl> ShortUrls { get; set; } = new List<ShortUrl>();
    }

}
