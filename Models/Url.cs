namespace url_shortener.Models;

public class Url
{
    public int Id { get; set; }
    public string OriginalUrl { get; set; }
    public string ShortUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpirationTime { get; set; }
    public int Clicks { get; set; } = 0;
}
