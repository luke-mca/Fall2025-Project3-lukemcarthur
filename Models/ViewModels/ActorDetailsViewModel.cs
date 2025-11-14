namespace LectureWebApp.Models.ViewModels
{
    public class ActorDetailsViewModel
    {
        public Actor Actor { get; set; }
        public IEnumerable<Movie> Movies { get; set; }

        public List<Tweet> Tweets { get; set; } = new();

        public double AverageSentiment { get; set; }
    }

    public class Tweet
    {
        public string Username { get; set; } = null!;
        public string Text { get; set; } = null!;
        public double Sentiment { get; set; }
    }
}
