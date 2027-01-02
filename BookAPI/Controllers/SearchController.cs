using BookAPI.Data;
using BookAPI.OpenLibrary;
using BookShared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AppDbContext _context;

        public SearchController(IHttpClientFactory httpClientFactory, AppDbContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        private static BookSearchResult ToSearchResult(OpenLibraryBook book, HashSet<string> ownedIsbns)
        {
            return new BookSearchResult
            {
                Title = book.Title,
                Author = book.AuthorNames?.FirstOrDefault(),
                Isbn = book.Isbns?.FirstOrDefault(i => i.Length == 13) ?? book.Isbns?.FirstOrDefault(),
                Year = book.FirstPublishYear,
                CoverUrl = book.CoverId > 0 ? $"https://covers.openlibrary.org/b/id/{book.CoverId}-M.jpg" : null,
                InLibrary = book.Isbns?.Any(ownedIsbns.Contains) ?? false
            };
        }

        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            var httpClient = _httpClientFactory.CreateClient("OpenLibrary");
            var url = $"search.json?q={Uri.EscapeDataString(q)}&limit=20&fields=title,author_name,first_publish_year,isbn,cover_i";
            try
            {
                var response = await httpClient.GetFromJsonAsync<OpenLibraryResponse>(url) ?? new OpenLibraryResponse();
                var ownedIsbns = await _context.Books.Select(b => b.Isbn).ToHashSetAsync();
                return Ok(response.Docs.Select(book => ToSearchResult(book, ownedIsbns)).ToList());
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Open Library could not be reached.");
            }
        }
    }
}
