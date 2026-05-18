using LMS.Models;
using LMS.Repositories;

namespace LMS.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public List<Author> GetAuthors() => _authorRepository.GetAll();
        public Author GetAuthorById(int id) => _authorRepository.GetById(id);
        public void AddAuthor(Author author) => _authorRepository.Add(author);
        public void UpdateAuthor(Author author) => _authorRepository.Update(author);
        public void DeleteAuthor(int id) => _authorRepository.Delete(id);
    }
}