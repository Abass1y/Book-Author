using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("/[controller]")]
public class BooksController : ControllerBase
{
    private static readonly List<string> AllowedCategories = new()
    {
        "Novel",
        "Documentary"
    };

    private static readonly List<Book> Books = new()
    {
        new Book { Id = 1, Title = "The Great Gatsby", Category = "Novel" },
        new Book { Id = 2, Title = "Life on Earth", Category = "Documentary" },
    };

    // GET /books
    [HttpGet]
    public ActionResult<List<Book>> Get()
    {
        return Ok(Books);
    }

    // POST /books
    [HttpPost]
    public ActionResult CreateBook([FromBody] BookRequest request)
    {
        // 4. Prevent Duplicate Titles (case-insensitive)
        if (Books.Any(b => b.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest("A book with the same title already exists.");
        }

        // Category validation
        if (!AllowedCategories.Contains(request.Category))
        {
            return BadRequest("Category is invalid.");
        }

        var newId = Books.Any() ? Books.Max(b => b.Id) + 1 : 1;

        var newBook = new Book
        {
            Id = newId,
            Title = request.Title,
            Category = request.Category
        };

        Books.Add(newBook);

        return Created($"/books/{newId}", null);
    }

    // 1. Get Single Book
    [HttpGet("{id:int}")]
    public ActionResult<Book> GetSingleBook(int id)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);
        
        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    // 2. Add an Update (PUT) endpoint
    [HttpPut("{id:int}")]
    public ActionResult UpdateBook(int id, [FromBody] BookRequest request)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);

        if (book is null)
        {
            return NotFound();
        }

        if (!AllowedCategories.Contains(request.Category))
        {
            return BadRequest("Category is invalid.");
        }

        // Reuse same allowed categories logic and update
        book.Title = request.Title;
        book.Category = request.Category;

        return NoContent();
    }

    // 3. Add a Get-By-Category endpoint
    [HttpGet("category/{category}")]
    public ActionResult<List<Book>> GetByCategory(string category)
    {
        var result = Books
            .Where(b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteBook(int id)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        Books.Remove(book);
        return NoContent();
    }
}
