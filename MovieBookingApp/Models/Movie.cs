using System.ComponentModel.DataAnnotations;
namespace MovieBookingApp.Models
{

    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public int Duration { get; set; }
    }
}
