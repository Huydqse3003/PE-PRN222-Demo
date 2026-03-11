using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.IServices
{
    public interface IAuthorService : IGenericService<Author>
    {
        List<Author> GetAllAuthorsWithBooks();
        Author? GetAuthorByIdWithBooks(int authorId);
    }
}
