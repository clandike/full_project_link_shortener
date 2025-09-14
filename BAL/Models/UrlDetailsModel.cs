namespace UrlShortener.BAL.Models
{
    public class UrlDetailsModel
    {
        public int UrlId { get; set; }

        public string CreatedBy { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int ClickCount { get; set; } = 0;
    }
}
