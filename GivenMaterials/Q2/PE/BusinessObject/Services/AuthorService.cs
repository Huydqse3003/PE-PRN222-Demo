using BusinessObject.IServices;
using DataAccess.Entities;
using DataAccess.IRepository;

namespace BusinessObject.Services
{
    public class AuthorService : GenericService<Author>, IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorService(IAuthorRepository authorRepository) : base(authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public List<Author> GetAllAuthorsWithBooks()
        {
            return _authorRepository.GetAllAuthorsWithBooks();
        }

        public Author? GetAuthorByIdWithBooks(int authorId)
        {
            return _authorRepository.GetAuthorByIdWithBooks(authorId);
        }
    }
}
