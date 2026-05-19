using System.Collections.Generic;
using System.Linq;

namespace MovieStreamingSystem
{
    public class MovieService
    {
        private ApplicationDbContext _context = new ApplicationDbContext();

        // Add Movie
        public void AddMovie(Movie movie)
        {
            var exists = _context.Movies
                .Any(m => m.Title == movie.Title);

            if (!exists)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();
            }
        }

        // Get All Movies
        public List<Movie> GetAllMovies()
        {
            return _context.Movies.ToList();
        }

        // Update Movie
        public void UpdateMovie(Movie movie)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
        }

        // Delete Movie
        public void DeleteMovie(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                _context.SaveChanges();
            }
        }
    }
}