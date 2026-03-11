using DataAccess.Entities;
using DataAccess.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(PePrn25fallB523Context context) : base(context)
        {
        }

        public List<Author> GetAllAuthorsWithBooks()
        {
            return _dbSet
                .Include(a => a.Books)
                .ToList();
        }

        public Author? GetAuthorByIdWithBooks(int authorId)
        {
            return _dbSet
                .Include(a => a.Books)
                .FirstOrDefault(a => a.AuthorId == authorId);
        }
    }
}
