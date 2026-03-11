using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BookEntity = DataAccess.Entities.Book;
using BusinessObject.IServices;

namespace RazorPage.Pages.Book
{
    public class DetailsModel : PageModel
    {
        private readonly IBookService _bookService;

        public DetailsModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public BookEntity? Book { get; set; }

        public void OnGet(int id)
        {
            // Lấy sách từ database theo id
            Book = _bookService.GetBookByIdWithAuthors(id);
        }
    }
}
