using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BookEntity = DataAccess.Entities.Book;
using AuthorEntity = DataAccess.Entities.Author;
using BusinessObject.IServices;

namespace RazorPage.Pages.Book
{
    public class IndexModel : PageModel
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;

        public IndexModel(IBookService bookService, IAuthorService authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
        }

        public List<BookEntity> Books { get; set; } = new List<BookEntity>();
        public List<AuthorEntity> Authors { get; set; } = new List<AuthorEntity>();

        [BindProperty(SupportsGet = true)]
        public int? SelectedAuthorId { get; set; }

        public void OnGet()
        {
            // Lấy tất cả tác giả từ database
            Authors = _authorService.GetAll();

            // Lọc theo tác giả nếu được chọn
            if (SelectedAuthorId.HasValue && SelectedAuthorId.Value > 0)
            {
                Books = _bookService.GetBooksByAuthorId(SelectedAuthorId.Value);
            }
            else
            {
                Books = _bookService.GetAllBooksWithAuthors();
            }
        }
    }
}
