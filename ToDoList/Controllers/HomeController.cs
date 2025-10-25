using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ToDoList.DataAccess;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;
        private ApplicationDBContext _context = new ApplicationDBContext();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var list = _context.Lists.AsQueryable();
            return View(list);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        
        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        public IActionResult Create(Lists lists)
        {
            _context.Lists.Add(lists);
            _context.SaveChanges();
            var list = _context.Lists.AsQueryable();
            return View(nameof(Index) , list.AsEnumerable());

        }
        public IActionResult Delete (int id)
        {
            var lists = _context.Lists.FirstOrDefault(c=> c.Id == id);
            _context.Lists.Remove(lists);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var lists = _context.Lists.FirstOrDefault(c => c.Id == id);

            return View(lists);

        }
        [HttpPost]
        public IActionResult Edit(Lists list)
        {
            _context.Lists.Update(list);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
