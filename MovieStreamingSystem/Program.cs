using System;
using System.Linq;

namespace MovieStreamingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("STARTING APP...");

            var movieService = new MovieService();
            var userService = new UserService();
            var watchlistService = new WatchlistService();
            var reviewService = new ReviewService();

            using (var context = new ApplicationDbContext())
            {
                // إنشاء Category إذا ما موجود
                var category = context.Categories.FirstOrDefault();

                if (category == null)
                {
                    category = new Category
                    {
                        Name = "Action"
                    };

                    context.Categories.Add(category);
                    context.SaveChanges();
                }

                // إضافة Movie
                movieService.AddMovie(new Movie
                {
                    Title = "Avatar",
                    Description = "Sci-Fi Movie",
                    ReleaseYear = 2009,
                    CategoryId = category.Id
                });

                // إضافة User
                userService.AddUser(new User
                {
                    Name = "Aaisha",
                    Email = "aaisha@gmail.com"
                });

                // إضافة Movie إلى Watchlist
                watchlistService.AddToWatchlist(1, 1);

                // إضافة Review
                reviewService.AddReview(new Review
                {
                    Comment = "Amazing Movie!",
                    Rating = 5,
                    UserId = 1,
                    MovieId = 1
                });
            }

            Console.WriteLine("Movie Added Successfully 🎉");
            Console.WriteLine("User Added Successfully 🎉");
            Console.WriteLine("Movie Added To Watchlist 🎉");
            Console.WriteLine("Review Added Successfully 🎉");
            Console.WriteLine("ENDING APP...");
        }
    }
}