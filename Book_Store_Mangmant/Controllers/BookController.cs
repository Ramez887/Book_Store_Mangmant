using Book_Store_Mangmant.Data;
using Book_Store_Mangmant.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book_Store_Mangmant.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbcontext _context;
        public BookController(ApplicationDbcontext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Index(string? search)
        {
            var books = _context.Books
                .Include(b => b.Author)
                .Where(b => b.IsDeleted == false);

            if (!string.IsNullOrWhiteSpace(search))
            {
                books = books.Where(b =>
                    b.Title.Contains(search) ||
                    (b.Author != null &&
                     b.Author.Name.Contains(search)));
            }

            ViewBag.Search = search;

            return View(books.ToList());
        }



        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Authors = _context.Athors.ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (!_context.Athors.Any(a => a.Id == book.AuthorId))
            {
                ModelState.AddModelError("AuthorId", "Select a valid author");
            }

            if (ModelState.IsValid)
            {
                var newBook = new Book();

                newBook.Title = book.Title;
                newBook.Price = book.Price;
                newBook.Quantity = book.Quantity;
                newBook.AuthorId = book.AuthorId;

                _context.Books.Add(newBook);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Authors = _context.Athors.ToList();

            return View(book);
        }



        [HttpGet]
        public IActionResult Edit(int id)
        {
            var book = _context.Books.Find(id);

            if (book == null || book.IsDeleted)
            {
                return NotFound();
            }

            ViewBag.Authors = _context.Athors.ToList();

            return View(book);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Book book)
        {
            var oldBook = _context.Books.Find(book.Id);

            if (oldBook == null || oldBook.IsDeleted)
            {
                return NotFound();
            }

            if (!_context.Athors.Any(a => a.Id == book.AuthorId))
            {
                ModelState.AddModelError("AuthorId", "Select a valid author");
            }

            if (ModelState.IsValid)
            {
                oldBook.Title = book.Title;
                oldBook.Price = book.Price;
                oldBook.Quantity = book.Quantity;
                oldBook.AuthorId = book.AuthorId;

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Authors = _context.Athors.ToList();
            ViewBag.Authors = _context.Athors.ToList();

            return View(book);
        }



        [HttpGet]
        public IActionResult Details(int id)
        {
            var book = _context.Books
                .Include(b => b.Author)
                .FirstOrDefault(b => b.Id == id);

            if (book == null || book.IsDeleted)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var book = _context.Books
                .Include(b => b.Author)
                .FirstOrDefault(b => b.Id == id);

            if (book == null || book.IsDeleted)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _context.Books.Find(id);

            if (book == null || book.IsDeleted)
            {
                return NotFound();
            }

            book.IsDeleted = true;

            _context.SaveChanges();

            TempData["Success"] = "Book deleted successfully.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult DeletedBooks()
        {
            var books = _context.Books
                .Include(b => b.Author)
                .Where(b => b.IsDeleted == true)
                .ToList();

            return View(books);
        }

    }
    }