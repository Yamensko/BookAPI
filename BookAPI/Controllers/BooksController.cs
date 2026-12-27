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
        public async Task <IActionResult> GetAll()
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task <IActionResult> GetById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPut("{id}")]
        public async Task <IActionResult> Update(int id, Book updated)
        {
            var existingBook = await _context.Books.FindAsync(id);
                if (existingBook == null) return NotFound();
                    existingBook.Name = updated.Name;
                    existingBook.Author = updated.Author;
                    existingBook.Description = updated.Description;
                    existingBook.Genre = updated.Genre;
                    existingBook.YearPublished = updated.YearPublished;
                    existingBook.Barcode = updated.Barcode;
                    existingBook.IsAvailable = updated.IsAvailable;
                    await _context.SaveChangesAsync();
                return Ok(existingBook);
        }

        [HttpDelete("{id}")]
        public async Task <IActionResult> Delete(int id)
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
            if( await _context.Books.AnyAsync(b => b.Barcode == book.Barcode)) return Conflict("A book with the same barcode already exists.");
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return Ok(book);
        }
    }
}
