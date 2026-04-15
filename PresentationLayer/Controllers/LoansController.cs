using BusinessLayer;
using DataLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace PresentationLayer.Controllers
{
    [Route("loans")]
    public class LoansController : Controller
    {
        private readonly LibraryContext _context;

        public LoansController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var loans = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .OrderByDescending(l => l.LoanDate)
                .ToList();

            return View(loans);
        }

        [HttpGet("details/{id:int}")]
        public IActionResult Details(int id)
        {
            var loan = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefault(l => l.Id == id);

            if (loan == null)
            {
                return NotFound();
            }

            return View(loan);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            FillLookups();
            return View(new Loan { LoanDate = DateTime.Now });
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Loan loan)
        {
            if (!ModelState.IsValid)
            {
                FillLookups(loan.BookId, loan.MemberId);
                return View(loan);
            }

            loan.LoanDate = DateTime.Now;
            _context.Loans.Add(loan);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            var loan = _context.Loans.Find(id);
            if (loan == null)
            {
                return NotFound();
            }

            FillLookups(loan.BookId, loan.MemberId);
            return View(loan);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Loan loan)
        {
            if (id != loan.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                FillLookups(loan.BookId, loan.MemberId);
                return View(loan);
            }

            _context.Loans.Update(loan);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            var loan = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefault(l => l.Id == id);

            if (loan == null)
            {
                return NotFound();
            }

            return View(loan);
        }

        [HttpPost("delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var loan = _context.Loans.Find(id);
            if (loan == null)
            {
                return NotFound();
            }

            _context.Loans.Remove(loan);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        private void FillLookups(int selectedBookId = 0, int selectedMemberId = 0)
        {
            ViewBag.Books = new SelectList(_context.Books.OrderBy(b => b.Title).ToList(), "Id", "Title", selectedBookId);
            ViewBag.Members = new SelectList(_context.Members.OrderBy(m => m.Name).ToList(), "Id", "Name", selectedMemberId);
        }
    }
}
