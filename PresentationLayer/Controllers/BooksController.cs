using BusinessLayer;
using DataLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PresentationLayer.Controllers
{
    [Route("books")]
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var books = _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .OrderBy(b => b.Title)
                .ToList();

            return View(books);
        }

        [HttpGet("details/{id:int}")]
        public IActionResult Details(int id)
        {
            var book = _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            FillLookups();
            return View(new Book());
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book, int[] selectedCategoryIds)
        {
            if (!ModelState.IsValid)
            {
                FillLookups(book.AuthorId, selectedCategoryIds);
                return View(book);
            }

            _context.Books.Add(book);
            _context.SaveChanges();

            var bookCategories = selectedCategoryIds
                .Distinct()
                .Select(categoryId => new BookCategory
                {
                    BookId = book.Id,
                    CategoryId = categoryId
                })
                .ToList();

            if (bookCategories.Count > 0)
            {
                _context.BookCategories.AddRange(bookCategories);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            var book = _context.Books
                .Include(b => b.BookCategories)
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            var selectedCategoryIds = book.BookCategories.Select(bc => bc.CategoryId).ToArray();
            FillLookups(book.AuthorId, selectedCategoryIds);

            return View(book);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Book book, int[] selectedCategoryIds)
        {
            if (id != book.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                FillLookups(book.AuthorId, selectedCategoryIds);
                return View(book);
            }

            _context.Books.Update(book);

            var existingCategories = _context.BookCategories.Where(bc => bc.BookId == id).ToList();
            _context.BookCategories.RemoveRange(existingCategories);

            var newBookCategories = selectedCategoryIds
                .Distinct()
                .Select(categoryId => new BookCategory
                {
                    BookId = id,
                    CategoryId = categoryId
                })
                .ToList();

            if (newBookCategories.Count > 0)
            {
                _context.BookCategories.AddRange(newBookCategories);
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            var book = _context.Books
                .Include(b => b.Author)
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpPost("delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        private void FillLookups(int selectedAuthorId = 0, IEnumerable<int>? selectedCategories = null)
        {
            ViewBag.Authors = new SelectList(_context.Authors.OrderBy(a => a.Name).ToList(), "Id", "Name", selectedAuthorId);
            ViewBag.Categories = _context.Categories.OrderBy(c => c.Name).ToList();
            ViewBag.SelectedCategoryIds = selectedCategories?.ToHashSet() ?? new HashSet<int>();
        }
    }
}
