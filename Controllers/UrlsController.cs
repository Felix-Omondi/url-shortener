using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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

        public UrlsController(AppDbContext context)
        {
            _context = context;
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

            return Ok(newUrl);
        }

        [HttpGet("/{shortCode}")]
        public async Task<IActionResult> RedirectToUrl(string shortCode)
        {
            var url = await _context.Urls.FirstOrDefaultAsync(u => u.ShortUrl == shortCode);
            if (url is null)
            {
                return NotFound();
            }

            if (url.ExpirationTime < DateTime.UtcNow)
            {
                return NotFound("Link already expired");
            }

            url.Clicks += 1;

            await _context.SaveChangesAsync();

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
            return NoContent();
        }
    }
}
