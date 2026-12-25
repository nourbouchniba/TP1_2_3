using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        public RentalService(
            ApplicationDbContext catalogDb,
            RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }

        public async Task<bool> RentMovieAsync(int movieId, int customerId)
        {
            var movie = await _catalogDb.Movies
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie == null || !movie.IsAvailable)
                return false;

            var customerExists = await _rentalDb.Customers
                .AnyAsync(c => c.Id == customerId);

            if (!customerExists)
                return false;

            // Réserver le film dans CinemaDb
            movie.IsAvailable = false;

            try
            {
                await _catalogDb.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Le film a été modifié par une autre opération
                return false;
            }

            try
            {
                // Enregistrer la location dans RentalDb
                var rental = new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.Now
                };

                _rentalDb.Rentals.Add(rental);
                await _rentalDb.SaveChangesAsync();

                return true;
            }
            catch
            {
                // Compensation : remettre le film disponible
                movie.IsAvailable = true;
                await _catalogDb.SaveChangesAsync();

                return false;
            }
        }
    }
}