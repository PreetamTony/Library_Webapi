using LibraryManagement.Models;
using LibraryManagement.Repository;

namespace LibraryManagement.Service
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task AddBookAsync(Book book)
        {
            // Business Rule 1: Book title should not be empty
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                throw new ArgumentException("Book title should not be empty.");
            }

            // Business Rule 2: Author name should not be empty
            if (string.IsNullOrWhiteSpace(book.Author))
            {
                throw new ArgumentException("Author name should not be empty.");
            }

            // Business Rule 3: Available copies should be greater than or equal to 0
            if (book.AvailableCopies < 0)
            {
                throw new ArgumentException("Available copies should be greater than or equal to 0.");
            }

            await _bookRepository.AddBookAsync(book);
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);
            
            // Business Rule 7: If a book is not found by ID, return 404 Not Found
            if (book == null)
            {
                throw new KeyNotFoundException($"Book with ID {id} not found.");
            }

            return book;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _bookRepository.GetAllBooksAsync();
        }

        public async Task<IEnumerable<Book>> SearchBooksByTitleAsync(string title)
        {
            return await _bookRepository.SearchBooksByTitleAsync(title);
        }
    }
}