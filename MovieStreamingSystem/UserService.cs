using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace MovieStreamingSystem
{
    public class UserService
    {
        private ApplicationDbContext _context = new ApplicationDbContext();

        // Add User
        public void AddUser(User user)
        {
            var exists = _context.Users
                .Any(u => u.Email == user.Email);

            if (!exists)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
            }
        }

        // Get All Users
        public List<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        // Get User with Watchlist
        public User GetUserWithWatchlist(int userId)
        {
            return _context.Users
             .Include(u => u.Watchlists)
                .ThenInclude(w => w.Movie)
                .FirstOrDefault(u => u.Id == userId);
        }
    }
}