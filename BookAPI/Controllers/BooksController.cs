using BookAPI.Data;
using BookShared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Books.Include(b => b.Genres).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _context.Books.Include(b => b.Genres).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Book updated)
        {
            var existingBook = await _context.Books.Include(b => b.Genres).FirstOrDefaultAsync(b => b.Id == id);
            if (existingBook == null) return NotFound();
            updated.Isbn = CleanIsbn(updated.Isbn);
            if (await _context.Books.AnyAsync(b => b.Isbn == updated.Isbn && b.Id != id)) return Conflict("A book with the same ISBN already exists.");

            existingBook.Name = updated.Name;
            existingBook.Author = updated.Author;
            existingBook.Description = updated.Description;
            existingBook.Genres = await FindGenres(updated.Genres);
            existingBook.YearPublished = updated.YearPublished;
            existingBook.Isbn = updated.Isbn;
            existingBook.IsAvailable = updated.IsAvailable;
            existingBook.CoverUrl = updated.CoverUrl;
            existingBook.OwnCoverUrl = updated.OwnCoverUrl;
            existingBook.UseOwnCover = updated.UseOwnCover;
            await _context.SaveChangesAsync();
            return Ok(existingBook);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Book book)
        {
            book.Isbn = CleanIsbn(book.Isbn);
            if (await _context.Books.AnyAsync(b => b.Isbn == book.Isbn)) return Conflict("A book with the same ISBN already exists.");
            book.Genres = await FindGenres(book.Genres);
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return Ok(book);
        }

        private async Task<List<Genre>> FindGenres(List<Genre> selected)
        {
            var ids = selected.Select(g => g.Id).ToList();
            return await _context.Genres.Where(g => ids.Contains(g.Id)).ToListAsync();
        }

        private static string CleanIsbn(string isbn)
        {
            return isbn.Replace("-", "").Replace(" ", "");
        }
    }
}
