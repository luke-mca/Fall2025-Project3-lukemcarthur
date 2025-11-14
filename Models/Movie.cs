using System.ComponentModel.DataAnnotations;

namespace LectureWebApp.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }   // Primary Key (auto-generated)

        [Required]
        public string Title { get; set; }

        [Display(Name = "IMDB Link")]
        public string? ImdbUrl { get; set; }   // stored as string, rendered as <a> in views
        public string? Genre { get; set; }

        [Display(Name = "Year of Release")]
        public int Year { get; set; }

        [Display(Name = "Poster")]
        public byte[]? Poster { get; set; }   // image stored in database
    }
}
