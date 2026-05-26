using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Models;
using LibraryApi.Data;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;

    public BooksController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/books - получить все книги
    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetAll()
    {
        var books = await _db.Books
            .OrderBy(b => b.IsRead)
            .ThenByDescending(b => b.AddedAt)
            .ToListAsync();
        return Ok(books);
    }

    // GET: api/books/{id} - получить книгу по ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null)
            return NotFound(new { message = $"Книга с id={id} не найдена" });
        return Ok(book);
    }

    // POST: api/books - добавить новую книгу
    [HttpPost]
    public async Task<ActionResult<Book>> Create([FromBody] Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            return BadRequest(new { message = "Название книги не может быть пустым" });

        var newBook = new Book
        {
            Title = book.Title.Trim(),
            Author = book.Author?.Trim() ?? "",
            Description = book.Description?.Trim() ?? "",
            IsRead = false,
            AddedAt = DateTime.UtcNow
        };

        _db.Books.Add(newBook);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = newBook.Id }, newBook);
    }

    // PUT: api/books/{id} - обновить книгу
    [HttpPut("{id}")]
    public async Task<ActionResult<Book>> Update(int id, [FromBody] Book updated)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null)
            return NotFound(new { message = $"Книга с id={id} не найдена" });

        if (string.IsNullOrWhiteSpace(updated.Title))
            return BadRequest(new { message = "Название книги не может быть пустым" });

        book.Title = updated.Title;
        book.Author = updated.Author ?? "";
        book.Description = updated.Description ?? "";
        book.IsRead = updated.IsRead;
        await _db.SaveChangesAsync();
        return Ok(book);
    }

    // DELETE: api/books/{id} - удалить книгу
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null)
            return NotFound(new { message = $"Книга с id={id} не найдена" });

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}