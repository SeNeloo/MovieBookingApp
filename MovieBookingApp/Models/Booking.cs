using MovieBookingApp.Models;
using System.ComponentModel.DataAnnotations;

public class Booking
{
    public int Id { get; set; }

    public int MovieId { get; set; }
    public Movie? Movie { get; set; }

    public int CinemaId { get; set; }
    public Cinema? Cinema { get; set; }

    [Range(1, 10)]
    public int NumberOfSeats { get; set; }

    public string CustomerName { get; set; } = string.Empty;
}