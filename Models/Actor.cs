using System.ComponentModel.DataAnnotations;

namespace LectureWebApp.Models
{
    public class Actor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public string? Gender { get; set; }
        public int? Age { get; set; }

        [Display(Name = "IMDB Profile")]
        public string? IMDBLink { get; set; }
        public byte[]? Photo { get; set; }
    }
}
