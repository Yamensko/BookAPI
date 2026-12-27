using BookAPI.OpenLibrary;
using BookShared.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SearchController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private static BookSearchResult ToSearchResult(OpenLibraryBook book)
        {
            return new BookSearchResult
            {
                Title = book.Title,
                Author = book.AuthorNames?.FirstOrDefault(),
                Isbn = book.Isbns?.FirstOrDefault(i => i.Length == 13) ?? book.Isbns?.FirstOrDefault(),
                Year = book.FirstPublishYear,
                CoverUrl = book.CoverId > 0 ? $"https://covers.openlibrary.org/b/id/{book.CoverId}-M.jpg" : null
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
                return Ok(response.Docs.Select(ToSearchResult).ToList());
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Open Library could not be reached.");
            }
        }
    }
}
