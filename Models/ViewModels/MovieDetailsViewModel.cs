namespace LectureWebApp.Models.ViewModels
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; }
        public IEnumerable<Actor> Actors { get; set; }

        public List<Review> Reviews { get; set; } = new();

        public double AverageSentiment { get; set; }
    }

    public class Review
    {
        public string Text { get; set; } = null!;
        public double Sentiment { get; set; }
    }
}
