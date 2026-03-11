using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.IServices
{
    public interface IBookService : IGenericService<Book>
    {
        List<Book> GetAllBooksWithAuthors();
        Book? GetBookByIdWithAuthors(int bookId);
        List<Book> GetBooksByAuthorId(int authorId);
    }
}
