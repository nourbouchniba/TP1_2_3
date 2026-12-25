
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using TP2.Data;
using TP2.Models;

namespace TP2.Controllers;

public class ReviewController : Controller
{
    private readonly IMongoCollection<Review> _reviews;
    private readonly ApplicationDbContext _db;

    public ReviewController(
        IMongoDatabase database,
        IConfiguration configuration,
        ApplicationDbContext db)
    {
        _db = db;

        var collectionName =
            configuration["MongoDb:ReviewsCollectionName"];

        _reviews = database.GetCollection<Review>(collectionName);
    }

    // READ : tous les avis ou avis d'un film précis
    public async Task<IActionResult> Index(int? movieId)
    {
        var filter = movieId.HasValue
            ? Builders<Review>.Filter.Eq(r => r.MovieId, movieId.Value)
            : Builders<Review>.Filter.Empty;

        var reviews = await _reviews.Find(filter).ToListAsync();

        ViewBag.MovieId = movieId;

        return View(reviews);
    }

    // CREATE GET
    public async Task<IActionResult> Create(int? movieId)
    {
        ViewBag.FixedMovie = movieId.HasValue;

        if (movieId.HasValue)
        {
            var movie = await _db.Movies.FindAsync(movieId.Value);

            if (movie == null)
                return NotFound();

            ViewBag.MovieId = movie.Id;
            ViewBag.MovieName = movie.Name;
        }
        else
        {
            await LoadMovies();
        }

        return View();
    }

    // CREATE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int movieId,
        int rating,
        string comment,
        string? tags)
    {
        var movie = await _db.Movies.FindAsync(movieId);

        if (movie == null)
            ModelState.AddModelError("", "Film introuvable.");

        if (rating < 1 || rating > 5)
            ModelState.AddModelError("", "La note doit être entre 1 et 5.");

        if (string.IsNullOrWhiteSpace(comment))
            ModelState.AddModelError("", "Le commentaire est obligatoire.");

        if (!ModelState.IsValid)
        {
            ViewBag.FixedMovie = false;
            ViewBag.MovieId = movieId;

            if (movie != null)
                ViewBag.MovieName = movie.Name;

            await LoadMovies();

            return View();
        }

        var review = new Review
        {
            MovieId = movieId,
            Rating = rating,
            Comment = comment,
            Tags = string.IsNullOrWhiteSpace(tags)
                ? new List<string>()
                : tags.Split(',', StringSplitOptions.TrimEntries)
                      .Where(t => !string.IsNullOrWhiteSpace(t))
                      .ToList()
        };

        await _reviews.InsertOneAsync(review);

        return RedirectToAction(nameof(Index), new { movieId });
    }

    // DELETE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id, int? movieId)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out var objectId))
            return BadRequest();

        await _reviews.DeleteOneAsync(r => r.Id == objectId);

        return RedirectToAction(nameof(Index), new { movieId });
    }

    private async Task LoadMovies()
    {
        var movies = await _db.Movies
            .OrderBy(m => m.Name)
            .ToListAsync();

        ViewBag.Movies = new SelectList(movies, "Id", "Name");
    }
}
