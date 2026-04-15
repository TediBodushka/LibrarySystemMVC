using BusinessLayer;
using DataLayer;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers
{
    [Route("members")]
    public class MembersController : Controller
    {
        private readonly LibraryContext _context;

        public MembersController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View(_context.Members.OrderBy(m => m.Name).ToList());
        }

        [HttpGet("details/{id:int}")]
        public IActionResult Details(int id)
        {
            var member = _context.Members.FirstOrDefault(m => m.Id == id);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View(new Member());
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member member)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }

            _context.Members.Add(member);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Member member)
        {
            if (id != member.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(member);
            }

            _context.Members.Update(member);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            var member = _context.Members.FirstOrDefault(m => m.Id == id);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        [HttpPost("delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null)
            {
                return NotFound();
            }

            _context.Members.Remove(member);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
