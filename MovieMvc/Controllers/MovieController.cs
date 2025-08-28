using Microsoft.AspNetCore.Mvc;
using MovieMVC.Models;

namespace MovieMVC.Controllers
{
    public class MovieController : Controller
    {
        private List<Movie> _movies = new List<Movie>
        {
            new Movie { Id = 1, Name = "Inception", ShortDescription = "Giấc mơ trong giấc mơ", Price = 50, Director = "Christopher Nolan", Trailer = "https://www.youtube.com/watch?v=YoHD9XEInc0", WatchLink = "#", Image = "/images/inception.jpg" },
            new Movie { Id = 2, Name = "Avatar", ShortDescription = "Hành tinh Pandora", Price = 60, Director = "James Cameron", Trailer = "https://www.youtube.com/watch?v=5PSNL1qE6VY", WatchLink = "#", Image = "/images/avatar.jpg" },
            new Movie { Id = 3, Name = "Interstellar", ShortDescription = "Du hành không gian", Price = 70, Director = "Christopher Nolan", Trailer = "https://www.youtube.com/watch?v=zSWdZVtXT7E", WatchLink = "#", Image = "/images/interstellar.jpg" },
            new Movie { Id = 4, Name = "Titanic", ShortDescription = "Chuyến tàu định mệnh", Price = 40, Director = "James Cameron", Trailer = "https://www.youtube.com/watch?v=kVrqfYjkTdQ", WatchLink = "#", Image = "/images/titanic.jpg" },
            new Movie { Id = 5, Name = "The Dark Knight", ShortDescription = "Hiệp sĩ bóng đêm", Price = 80, Director = "Christopher Nolan", Trailer = "https://www.youtube.com/watch?v=EXeTwQWrcwY", WatchLink = "#", Image = "/images/darkknight.jpg" }
        };

        public IActionResult Index()
        {
            return View(_movies);
        }

        public IActionResult Details(int id)
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }
    }
}
