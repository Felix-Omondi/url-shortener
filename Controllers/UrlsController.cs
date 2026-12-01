using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RedisCachingLibrary;
using url_shortener.Data;
using url_shortener.Models;
using url_shortener.Services;

namespace url_shortener.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IRedisCacheService _cache;
        private readonly ILogger<UrlsController> _logger;

        public UrlsController(AppDbContext context, IRedisCacheService cache, ILogger<UrlsController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        [HttpPost("/shorten")]
        public async Task<IActionResult> CreateShortUrl(string url)
        {
            var uniqueId = UniqueIdGenerator.GenerateUrlId();
            var shortenedUrl = ShortUrlGenerator.GenerateShortUrl(uniqueId);

            var existingUrl = await _context.Urls.FirstOrDefaultAsync(u => u.ShortUrl == shortenedUrl);
            if (existingUrl is not null) return Ok(existingUrl);

            var newUrl = new Url
            {
                ShortUrl = shortenedUrl,
                OriginalUrl = url,
                // ExpirationTime = DateTime.UtcNow.AddMinutes(1) //  Set the validity of a shortened URL based on how long the destination content or offer stays relevant—ranging from minutes or hours for temporary access to never (no expiration) for permanent links.
            };

            _context.Urls.Add(newUrl);
            await _context.SaveChangesAsync();

            await _cache.SetAsync<Url>(newUrl.ShortUrl, newUrl);

            return Ok(newUrl);
        }

        [HttpGet("/{shortCode}")]
        public async Task<IActionResult> RedirectToUrl(string shortCode)
        {
            var cachedUrl = await _cache.GetAsync<Url>(shortCode);

            if (cachedUrl is not null)
            {
                _logger.LogInformation("FETCHING DATA FROM CACHE");
                if (cachedUrl.ExpirationTime < DateTime.UtcNow)
                {
                    await _cache.RemoveAsync<Url>(shortCode);
                    return NotFound("Link already expired");
                }

                await UpdateClicks(cachedUrl.ShortUrl);

                return Redirect(cachedUrl.OriginalUrl);
            }

            _logger.LogInformation("FETCHING DATA FROM DB");
            var url = await _context.Urls.FirstOrDefaultAsync(u => u.ShortUrl == shortCode);
            if (url is null)
            {
                return NotFound();
            }

            if (url.ExpirationTime < DateTime.UtcNow)
            {
                return NotFound("Link already expired");
            }

            await _cache.SetAsync<Url>(url.ShortUrl, url);

            await UpdateClicks(shortCode);

            return Redirect(url.OriginalUrl);
        }

        [HttpGet("/stats/{shortCode}")]
        public async Task<IActionResult> GetStatistics(string shortCode)
        {
            var url = await _context.Urls.FirstOrDefaultAsync(u => u.ShortUrl == shortCode);
            if (url is null) return NotFound();

            var clickStats = new ClickStatistic
            {
                ShortUrl = url.ShortUrl,
                Clicks = url.Clicks
            };

            return Ok(clickStats);
        }

        [HttpDelete("{shortCode}")]
        public async Task<IActionResult> DeleteUrl(string shortCode)
        {
            var url = await _context.Urls.FirstOrDefaultAsync(u => u.ShortUrl == shortCode);
            if (url is null) return NotFound();

            _context.Urls.Remove(url);
            await _context.SaveChangesAsync();

            await _cache.RemoveAsync<Url>(shortCode);
            return NoContent();
        }

        public async Task<bool> UpdateClicks(string shortCode)
        {
            int rowsAffected = await _context.Urls
                    .Where(u => u.ShortUrl == shortCode)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.Clicks, u => u.Clicks + 1));

            return rowsAffected > 0;
        }
    }
}
