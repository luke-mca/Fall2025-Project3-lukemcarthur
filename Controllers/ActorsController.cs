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
using VaderSharp2;

namespace LectureWebApp.Controllers
{
    public class ActorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly TwitterSimulationService _twitter;

        public ActorsController(ApplicationDbContext context, TwitterSimulationService twitter)
        {
            _context = context;
            _twitter = twitter;
        }

        // GET: Actors
        public async Task<IActionResult> Index()
        {
            return View(await _context.Actor.ToListAsync());
        }

        // GET: Actors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actor = await _context.Actor
                .FirstOrDefaultAsync(m => m.Id == id);
            if (actor == null)
            {
                return NotFound();
            }

            var movies = await _context.MovieActor
                .Include(m => m.Movie)
                .Where(m => m.ActorId == id)
                .Select(m => m.Movie!)
                .ToListAsync();

            var tweets = await _twitter.GenerateTweetsAsync(
                actor.Name
            );

            var analyzer = new SentimentIntensityAnalyzer();
            double sentimentTotal = 0;
            var tweetVMs = new List<Tweet>();

            foreach (var t in tweets.Items)
            {
                var sentiment = analyzer.PolarityScores(t.Text).Compound;
                sentimentTotal += sentiment;

                tweetVMs.Add(new Tweet
                {
                    Username = t.Username,
                    Text = t.Text,
                    Sentiment = sentiment
                });
            }

            double avgSentiment = tweetVMs.Count > 0 ? sentimentTotal / tweetVMs.Count : 0;

            var vm = new ActorDetailsViewModel
            {
                Actor = actor,
                Movies = movies,
                Tweets = tweetVMs,
                AverageSentiment = avgSentiment
            };

            return View(vm);
        }

        // GET: Actors/Photo/5
        public async Task<IActionResult> Photo(int? id)
        {
            if (id == null)
                return BadRequest();

            var actor = await _context.Actor.FirstOrDefaultAsync(m => m.Id == id);
            if (actor == null || actor.Photo == null)
                return NotFound();

            return File(actor.Photo, "image/jpg");
        }

        // GET: Actors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Actors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Gender,Age,IMDBLink")] Actor actor, IFormFile? Photo)
        {
            if (ModelState.IsValid)
            {
                if (Photo != null && Photo.Length > 0)
                {
                    using var stream = new MemoryStream();
                    await Photo.CopyToAsync(stream);
                    actor.Photo = stream.ToArray();
                }

                _context.Add(actor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(actor);
        }

        // GET: Actors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            Console.WriteLine("Getting Edit Page");
            if (id == null)
                return NotFound();

            var actor = await _context.Actor.FindAsync(id);
            if (actor == null)
                return NotFound();

            return View(actor);
        }

        // POST: Actors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Gender,Age,IMDBLink")] Actor actor, IFormFile? Photo)
        {
            if (id != actor.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (Photo != null && Photo.Length > 0)
                    {
                        using var stream = new MemoryStream();
                        await Photo.CopyToAsync(stream);
                        actor.Photo = stream.ToArray();
                    }
                    else
                    {
                        // Preserve existing photo
                        var existingActor = await _context.Actor.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
                        actor.Photo = existingActor?.Photo;
                    }

                    _context.Update(actor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ActorExists(actor.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(actor);
        }

        // GET: Actors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var actor = await _context.Actor.FirstOrDefaultAsync(m => m.Id == id);
            if (actor == null)
                return NotFound();

            return View(actor);
        }

        // POST: Actors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var actor = await _context.Actor.FindAsync(id);
            if (actor != null)
                _context.Actor.Remove(actor);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ActorExists(int id)
        {
            return _context.Actor.Any(e => e.Id == id);
        }
    }
}
