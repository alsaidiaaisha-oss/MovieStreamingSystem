using System;
using System.Linq;

namespace MovieStreamingSystem
{
    public class WatchlistService
    {
        private ApplicationDbContext _context = new ApplicationDbContext();

        // Add Movie To Watchlist
        public void AddToWatchlist(int userId, int movieId)
        {
            // منع التكرار
            var exists = _context.Watchlists
                .Any(w => w.UserId == userId && w.MovieId == movieId);

            if (!exists)
            {
                var watchlist = new Watchlist
                {
                    UserId = userId,
                    MovieId = movieId,
                    AddedDate = DateTime.Now
                };

                _context.Watchlists.Add(watchlist);
                _context.SaveChanges();
            }
        }
    }
}