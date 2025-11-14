using LectureWebApp.Data;
using LectureWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LectureWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {

            var movieTitles = await _context.Movie
                .Select(m => m.Title)
                .ToListAsync();

            var actorNames = await _context.Actor
                .Select(a => a.Name)
                .ToListAsync();

            var homeVm = new HomeViewModel
            {
                MovieTitles = movieTitles,
                ActorNames = actorNames
            };

            return View(homeVm);
        }
    }
}
