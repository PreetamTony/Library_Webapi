using LibraryManagement.Models;

namespace LibraryManagement.Service
{
    public interface IBookService
    {
        Task AddBookAsync(Book book);
        Task<Book?> GetBookByIdAsync(int id);
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<IEnumerable<Book>> SearchBooksByTitleAsync(string title);
    }
}