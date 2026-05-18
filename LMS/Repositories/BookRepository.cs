using LMS.Data;
using LMS.Models;

namespace LMS.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Book> GetAll() => _context.Books.ToList();
        public Book GetById(int id) => _context.Books.FirstOrDefault(x => x.BookId == id);

        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Update(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = _context.Books.FirstOrDefault(x => x.BookId == id);
            if (data != null)
            {
                _context.Books.Remove(data);
                _context.SaveChanges();
            }
        }
    }
}