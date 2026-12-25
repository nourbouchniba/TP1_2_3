using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP2.Data;
using TP2.Services;

namespace TP2.Controllers
{
    public class RentalController : Controller
    {
        private readonly RentalService _rentalService;
        private readonly RentalDbContext _rentalDb;

        public RentalController(
            RentalService rentalService,
            RentalDbContext rentalDb)
        {
            _rentalService = rentalService;
            _rentalDb = rentalDb;
        }

        [HttpGet]
        public IActionResult Rent(int movieId)
        {
            ViewBag.MovieId = movieId;

            ViewBag.Customers = new SelectList(
                _rentalDb.Customers.ToList(),
                "Id",
                "Name"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int movieId, int customerId)
        {
            bool success = await _rentalService.RentMovieAsync(
                movieId, customerId);

            if (success)
                TempData["Message"] = "Location effectuée avec succès !";
            else
                TempData["Message"] = "Location impossible. Le film est indisponible ou une erreur est survenue.";

            return RedirectToAction("Details", "Movie", new { id = movieId });
        }
    }
}