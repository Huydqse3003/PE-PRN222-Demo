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
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(PePrn25fallB523Context context) : base(context)
        {
        }

        public List<Book> GetAllBooksWithAuthors()
        {
            return _dbSet
                .Include(b => b.Authors)
                .Include(b => b.Genre)
                .ToList();
        }

        public Book? GetBookByIdWithAuthors(int bookId)
        {
            return _dbSet
                .Include(b => b.Authors)
                .Include(b => b.Genre)
                .FirstOrDefault(b => b.BookId == bookId);
        }

        public List<Book> GetBooksByAuthorId(int authorId)
        {
            return _dbSet
                .Include(b => b.Authors)
                .Include(b => b.Genre)
                .Where(b => b.Authors.Any(a => a.AuthorId == authorId))
                .ToList();
        }
    }
}
