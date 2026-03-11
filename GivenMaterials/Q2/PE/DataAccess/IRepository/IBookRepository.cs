using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.IRepository
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        List<Book> GetAllBooksWithAuthors();
        Book? GetBookByIdWithAuthors(int bookId);
        List<Book> GetBooksByAuthorId(int authorId);
    }
}
