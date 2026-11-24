using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProductsApi.Data;
using ProductsApi.models;

namespace ProductsApi.Service
{
    public class BookService : IBookService
    {
        public List<BookData> GetAllBooks()
        {
            return Books.bookList;
        }

        public BookData? getBookById(int? BookId)
        {
            var book = Books.bookList.Find(b => b.Id == BookId);
            if (book == null) return null;

            return book;
        }
    
        public BookData? createBook(BookData? newBook)
        {

            if (newBook == null) return null;

           return newBook;

        }

        public BookData? deleteBook(int? bookId)
        {
            var selectedBook = Books.bookList.FirstOrDefault(book => book.Id == bookId);
            if (selectedBook == null)
            {
                return null;
            }

            return selectedBook;
        }

        public List<BookData>? getBookByStatus(bool? status)
        {
            var books = Books.bookList.FindAll(book => book.IsAvailable == status);
            if (books == null) return null;

            return books;
        }

        public bool updateBook(int bookId, BookData updatedBook)
        {
            var selectedBook = Books.bookList.FirstOrDefault(book => book.Id == bookId);
            if (selectedBook == null) return false;

            selectedBook.Title = updatedBook.Title != string.Empty ? updatedBook.Title : selectedBook.Title;
            selectedBook.Author = updatedBook.Author != string.Empty ? updatedBook.Author : selectedBook.Author;
            selectedBook.Price = updatedBook.Price;
            selectedBook.Genre = updatedBook.Genre != string.Empty ? updatedBook.Genre : selectedBook.Genre;
            selectedBook.IsAvailable = updatedBook.IsAvailable;

            return true;
        }
    }
}
