using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LectureWebApp.Data;
using LectureWebApp.Models;
using LectureWebApp.Models.ViewModels;
using System.Numerics;
using VaderSharp2;

namespace LectureWebApp.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly MovieReview _review;

        public MoviesController(ApplicationDbContext context, MovieReview review)
        {
            _context = context;
            _review = review;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            return View(await _context.Movie.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            var actors = await _context.MovieActor
                .Include(m => m.Actor)
                .Where(m => m.MovieId == id)
                .Select(m => m.Actor!)
                .ToListAsync();

            var reviews = await _review.GenerateReviewsAsync(
                movie.Title,
                movie.Year
            );

            var analyzer = new SentimentIntensityAnalyzer();
            double sentimentTotal = 0;
            var reviewVMs = new List<Review>();

            foreach (var t in reviews.Items)
            {
                var sentiment = analyzer.PolarityScores(t.Text).Compound;
                sentimentTotal += sentiment;

                reviewVMs.Add(new Review
                {
                    Text = t.Text,
                    Sentiment = sentiment
                });
            }

            double avgSentiment = reviewVMs.Count > 0 ? sentimentTotal / reviewVMs.Count : 0;


            var vm = new MovieDetailsViewModel()
            {
                Movie = movie,
                Actors = actors,
                Reviews = reviewVMs,
                AverageSentiment = avgSentiment,
            };

            return View(vm);
        }

        // GET: Movies/Poster/5
        public async Task<IActionResult> Poster(int? id)
        {
            if (id == null)
                return BadRequest();

            var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null || movie.Poster == null)
                return NotFound();

            return File(movie.Poster, "image/jpg");
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,ImdbUrl,Genre,Year")] Movie movie, IFormFile? Poster)
        {
            if (ModelState.IsValid)
            {
                if (Poster != null && Poster.Length > 0)
                {
                    using var stream = new MemoryStream();
                    await Poster.CopyToAsync(stream);
                    movie.Poster = stream.ToArray();
                }

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movie.FindAsync(id);
            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ImdbUrl,Genre,Year")] Movie movie, IFormFile? Poster)
        {
            if (id != movie.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (Poster != null && Poster.Length > 0)
                    {
                        using var stream = new MemoryStream();
                        await Poster.CopyToAsync(stream);
                        movie.Poster = stream.ToArray();
                    }
                    else
                    {
                        // Preserve existing poster
                        var existingMovie = await _context.Movie.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
                        movie.Poster = existingMovie?.Poster;
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movie.FindAsync(id);
            if (movie != null)
                _context.Movie.Remove(movie);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movie.Any(e => e.Id == id);
        }
    }
}
