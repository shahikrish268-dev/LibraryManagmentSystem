using LMS.Data;
using LMS.Models;

namespace LMS.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryDbContext _context;

        public AuthorRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Author> GetAll() => _context.Authors.ToList();
        public Author GetById(int id) => _context.Authors.FirstOrDefault(x => x.AuthorId == id);

        public void Add(Author author)
        {
            _context.Authors.Add(author);
            _context.SaveChanges();
        }

        public void Update(Author author)
        {
            _context.Authors.Update(author);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = _context.Authors.FirstOrDefault(x => x.AuthorId == id);
            if (data != null)
            {
                _context.Authors.Remove(data);
                _context.SaveChanges();
            }
        }
    }
}