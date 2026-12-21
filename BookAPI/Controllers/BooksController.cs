using BookAPI.Data;
using BookAPI.Models;
using Microsoft.AspNetCore.Mvc;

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
        public IActionResult GetAll()
        {
            return Ok(_context.Books.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Book updated)
        {
            var existingBook = _context.Books.Find(id);
                if (existingBook == null) return NotFound();
                    existingBook.Name = updated.Name;
                    existingBook.Author = updated.Author;
                    existingBook.Description = updated.Description;
                    existingBook.Genre = updated.Genre;
                    existingBook.YearPublished = updated.YearPublished;
                    existingBook.Barcode = updated.Barcode;
                    existingBook.IsAvailable = updated.IsAvailable;
                    _context.SaveChanges();
                return Ok(existingBook);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            if(_context.Books.Any(b => b.Barcode == book.Barcode)) return Conflict("A book with the same barcode already exists.");
            _context.Books.Add(book);
            _context.SaveChanges();
            return Ok(book);
        }
    }
}
