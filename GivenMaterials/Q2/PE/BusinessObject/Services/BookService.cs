using BusinessObject.IServices;
using DataAccess.Entities;
using DataAccess.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Services
{
    public class BookService : GenericService<Book>, IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository) : base(bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public List<Book> GetAllBooksWithAuthors()
        {
            return _bookRepository.GetAllBooksWithAuthors();
        }

        public Book? GetBookByIdWithAuthors(int bookId)
        {
            return _bookRepository.GetBookByIdWithAuthors(bookId);
        }

        public List<Book> GetBooksByAuthorId(int authorId)
        {
            return _bookRepository.GetBooksByAuthorId(authorId);
        }
    }
}
