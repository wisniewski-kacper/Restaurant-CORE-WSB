using System.ComponentModel.DataAnnotations;

namespace RestaurantCRM.Core.Models;

public class UpdateReservationRequest
{
    [Required]
    [MinLength(2)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required]
    public DateTime ReservationDate { get; set; }

    [Required]
    public string ReservationTime { get; set; } = string.Empty;

    [Required]
    [Range(1, 20)]
    public int NumberOfGuests { get; set; }

    [Required]
    [Range(1, 100)]
    public int TableNumber { get; set; }

    public string? Notes { get; set; }

    public string Status { get; set; } = "Pending";
}
