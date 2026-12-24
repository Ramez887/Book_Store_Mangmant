using Book_Store_Mangmant.Data;
using Book_Store_Mangmant.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book_Store_Mangmant.Controllers
{
    public class AuthorController : Controller
    {
        private readonly ApplicationDbcontext _context;

        public AuthorController(ApplicationDbcontext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var stt = _context.Athors.ToList();
            return View(stt);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Author author)
        {
            if (ModelState.IsValid)
            {
                var nrssd = new Author();
                nrssd.Name = author.Name;
                nrssd.Country = author.Country;

                _context.Athors.Add(nrssd);
                _context.SaveChanges();

                RedirectToAction("Index");
            }
            return View(author);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var stt = _context.Athors.Find(id);

            if (stt == null)
            {
                return NotFound();
            }

             return View(stt);
        }

        [HttpPost]
        public IActionResult Edit(Author id)
        {
            var oldatuthor = _context.Athors.Find(id);

            if (oldatuthor == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {

                oldatuthor.Name = oldatuthor.Name;
                oldatuthor.Country = oldatuthor.Country;

                _context.SaveChanges();
                RedirectToAction("Index");
            }

            return View(oldatuthor);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var author = _context.Athors
                .Include(a => a.Books)
                .FirstOrDefault(a => a.Id == id);

            if (author == null)
            {
                return NotFound();
            }

            return View(author);
        }


        [HttpGet]

        public IActionResult Delete(int id)
        {
            var stt = _context.Athors.Find(id);
            if (stt == null)
            {
                return NotFound();
            }

            return View(stt);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var author = _context.Athors.Find(id);

            if (author == null)
            {
                return NotFound();
            }

            bool hasBooks = _context.Books
                .Any(b => b.AuthorId == id);

            if (hasBooks)
            {
                TempData["Error"] = "This author has books.";

                return RedirectToAction("Index");
            }

            _context.Athors.Remove(author);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
