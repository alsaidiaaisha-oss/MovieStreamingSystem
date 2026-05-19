using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace MovieStreamingSystem
{
    public class ReviewService
    {
        private ApplicationDbContext _context = new ApplicationDbContext();

        // Add Review
        public void AddReview(Review review)
        {
            _context.Reviews.Add(review);
            _context.SaveChanges();
        }

        // Get Reviews Per Movie
        public List<Review> GetReviewsByMovie(int movieId)
        {
            return _context.Reviews
                .Include(r => r.User)
                .Where(r => r.MovieId == movieId)
                .ToList();
        }
    }
}