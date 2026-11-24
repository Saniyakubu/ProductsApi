using Microsoft.AspNetCore.Mvc;
using ProductsApi.models;

namespace ProductsApi.Service
{
    public interface IBookService
    {
        List<BookData> GetAllBooks();
        BookData? getBookById(int? BookId);
        List<BookData>? getBookByStatus(bool? status);

        BookData? createBook(BookData? newBook);

        bool updateBook(int bookId, BookData updatedBook);

        BookData? deleteBook(int? bookId);


    }
}
