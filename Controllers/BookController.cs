using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductsApi.Data;
using ProductsApi.models;
using ProductsApi.Service;

namespace ProductsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController(IBookService _bookService) : ControllerBase
    {
        
        [HttpGet("all")]
        public ActionResult<List<BookData>> GetAllBooks()
        {
            return Ok(_bookService.GetAllBooks());
        }

        [HttpGet("{bookId}")]
        public ActionResult<BookData> getBookById(int BookId)
        {
           var book = _bookService.getBookById(BookId);


            if (book == null) return NotFound();


            return Ok(book);
        }

        [HttpGet("status/{status}")]
        public ActionResult<List<BookData>> getBookByStatus(bool status)
        {
            var book = _bookService.getBookByStatus(status);
            if (book == null) return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public ActionResult<BookData> createBook(BookData newBook)
        {
            var newData = _bookService.createBook(newBook);
            if (newData == null) return BadRequest();

            Books.bookList.Add(newData);

            return CreatedAtAction(nameof(getBookById), new { BookId = newData.Id }, newData);
        }

        [HttpPut("{bookId}")]
        public IActionResult updateBook(int bookId, BookData updatedBook)
        {
            var selectedBook = _bookService.updateBook(bookId, updatedBook);

            if (selectedBook == false) return NotFound();


            return NoContent();

        }

        [HttpDelete("{bookID}")]
        public IActionResult deleteBook(int bookId)
        {
            var bookToDelete = _bookService.deleteBook(bookId);
            if (bookToDelete == null) return NotFound();

            Books.bookList.Remove(bookToDelete);

            return NoContent();

        }
    }
}
