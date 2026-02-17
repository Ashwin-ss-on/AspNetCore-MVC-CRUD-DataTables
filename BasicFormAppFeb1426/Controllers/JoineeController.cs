using BasicFormAppFeb1426.Data;
using BasicFormAppFeb1426.Models;
using Microsoft.AspNetCore.Mvc;

namespace BasicFormAppFeb1426.Controllers
{
    public class JoineeController:Controller
    {
        private readonly ApplicationDbContext _context;

        public JoineeController(ApplicationDbContext context)
        { 
        _context = context;
        }

        public IActionResult Index()
        {
            var show = _context.Application.ToList();
            return View(show);
        }

        public IActionResult Create() 
        {
            return View();
        }

        [HttpPost]

        public IActionResult Create(Joiners asfor) 
        {
            if (ModelState.IsValid)
            {
                _context.Application.Add(asfor);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(asfor);
        }

        public IActionResult Edit(int Id)
        {
            var joinp = _context.Application.Find(Id);
            return View(joinp);
        }
        [HttpPost]
        public IActionResult Edit(Joiners joined)
        {
            if (ModelState.IsValid)
            {
                _context.Application.Update(joined);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(joined);
        }

        public IActionResult Delete(int Id)
        { 
        var noneed = _context.Application.Find(Id);
            _context.Application.Remove(noneed);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
