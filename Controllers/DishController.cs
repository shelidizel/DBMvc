using DBMvc.Data;
using DBMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DBMvc.Controllers
{
    public class DishController : Controller
    {
        private readonly DishesContext _context;
        public DishController(DishesContext context) {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var dishes = await _context.Dishes.ToListAsync();
            return View(dishes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("Id, Name, Price, Image")] Dish dish)
        {
            if(ModelState.IsValid)
            {
                _context.Dishes.Add(dish);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(dish);
        }
    }
}
