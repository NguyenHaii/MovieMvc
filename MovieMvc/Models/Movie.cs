namespace MovieMVC.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public decimal Price { get; set; }
        public string Director { get; set; }
        public string Trailer { get; set; } 
        public string WatchLink { get; set; }
        public string Image { get; set; }
    }
}
