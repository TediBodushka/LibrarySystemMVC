using DataLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PresentationLayer.ViewModels;

namespace PresentationLayer.Controllers
{
    [Route("")]
    public class HomeController : Controller
    {
        private readonly LibraryContext _context;

        public HomeController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                BooksCount = _context.Books.Count(),
                AuthorsCount = _context.Authors.Count(),
                MembersCount = _context.Members.Count(),
                LoansCount = _context.Loans.Count(),
                LatestBooks = _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                    .OrderByDescending(b => b.Id)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }
    }
}
