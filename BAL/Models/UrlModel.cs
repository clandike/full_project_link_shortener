namespace UrlShortener.BAL.Models
{
    public class UrlModel
    {
        public int Id { get; set; }

        public required string OriginalUrl { get; set; }

        public required string ShortedUrl { get; set; }

        public string UserId { get; set; }
    }
}
