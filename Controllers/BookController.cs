using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsApi.Data;
using ProductsApi.models;
using ProductsApi.Service;
using System.Net;

namespace ProductsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController(BookContexApi _Context) : ControllerBase
    {

        //private readonly BookContexApi _Context;

        //public BookController(BookContexApi context)
        //{
        //    _Context = context;
        //}

        [HttpGet("all")]
        public async Task<ActionResult<List<BookData>>> GetAllBooks()
        {
            return Ok(await _Context.Books.ToListAsync());
        }

        [HttpGet("{bookId}")]
        public async Task<ActionResult<BookData>> getBookById(int BookId)
        {
            var book = await _Context.Books.FindAsync(BookId);

            if (book == null) return NotFound();


            return Ok(book);
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<List<BookData>>> getBookByStatus(bool status)
        {
            //var book = await _Context.Books.FindAsync(status);
            var books = await _Context.Books.Where(b => b.IsAvailable == status).ToListAsync();

            if (books.Count == 0) return NotFound();

            return Ok(books);
        }

        [HttpPost]
        public async Task<ActionResult<BookData>> createBook(BookData newBook)
        {
            if (newBook == null) return BadRequest();

            _Context.Books.Add(newBook);
            await _Context.SaveChangesAsync();


            return CreatedAtAction(nameof(getBookById), new { BookId = newBook.Id }, newBook);
        }

        [HttpPut("{bookId}")]
        public async Task<IActionResult> updateBook(int bookId, BookData updatedBook)
        {
            var selectedBook = await _Context.Books.FindAsync(bookId);

            if (selectedBook == null) return NotFound();


            selectedBook.Title = updatedBook.Title != string.Empty ? updatedBook.Title : selectedBook.Title;
            selectedBook.Author = updatedBook.Author != string.Empty ? updatedBook.Author : selectedBook.Author;
            selectedBook.Price = updatedBook.Price;
            selectedBook.Genre = updatedBook.Genre != string.Empty ? updatedBook.Genre : selectedBook.Genre;
            selectedBook.IsAvailable = updatedBook.IsAvailable;

            await _Context.SaveChangesAsync();



            return NoContent();

        }

        [HttpDelete("{bookID}")]
        public async Task<IActionResult> deleteBook(int bookId)
        {
            //var bookToDelete = _bookService.deleteBook(bookId);
            var bookToDelete = await _Context.Books.FindAsync(bookId);

            if (bookToDelete == null) return NotFound();

            //Books.bookList.Remove(bookToDelete);
            await _Context.Books.ExecuteDeleteAsync();

            return NoContent();

        }
    } 
}
