using Book_Store_Mangmant.Data;
using Book_Store_Mangmant.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Book_Store_Mangmant.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbcontext _context;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbcontext context)
        {
            _logger = logger;
            _context = context;
        }
        public IActionResult Index()
        {
            var books = _context.Books
                .Where(b => b.IsDeleted == false);

            ViewBag.TotalAuthors = _context.Athors.Count();

            ViewBag.TotalBooks = books.Count();

            ViewBag.DeletedBooks = _context.Books
                .Count(b => b.IsDeleted == true);

            ViewBag.TotalQuantity = books
                .Sum(b => b.Quantity);

            ViewBag.TotalValue = books
                .Sum(b => b.Price * b.Quantity);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
