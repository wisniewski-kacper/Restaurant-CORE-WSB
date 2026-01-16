using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using RestaurantCRM.Core.Data;
using RestaurantCRM.Core.Models;

namespace RestaurantCRM.Core.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly CoreDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;

    public ReservationsController(CoreDbContext context, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Pobiera listę wszystkich rezerwacji
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetAll(
        [FromQuery] string? status = null,
        [FromQuery] DateTime? date = null)
    {
        var query = _context.Reservations.AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(r => r.Status == status);
        }

        if (date.HasValue)
        {
            query = query.Where(r => r.ReservationDate.Date == date.Value.Date);
        }

        var reservations = await query
            .OrderByDescending(r => r.ReservationDate)
            .ThenBy(r => r.ReservationTime)
            .ToListAsync();

        return Ok(reservations);
    }

    /// <summary>
    /// Pobiera rezerwację po ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Reservation>> GetById(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);

        if (reservation == null)
        {
            return NotFound(new { message = "Rezerwacja nie została znaleziona" });
        }

        return Ok(reservation);
    }

    /// <summary>
    /// Tworzy nową rezerwację
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Reservation>> Create([FromBody] CreateReservationRequest request)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";

        var reservation = new Reservation
        {
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            CustomerPhone = request.CustomerPhone,
            ReservationDate = request.ReservationDate,
            ReservationTime = TimeSpan.Parse(request.ReservationTime),
            NumberOfGuests = request.NumberOfGuests,
            TableNumber = request.TableNumber,
            Notes = request.Notes,
            Status = "Pending",
            CreatedBy = username,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        await LogAction("CRUD", $"Utworzono rezerwację ID: {reservation.Id} dla {reservation.CustomerName}", username);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    /// <summary>
    /// Aktualizuje rezerwację
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Reservation>> Update(int id, [FromBody] UpdateReservationRequest request)
    {
        var reservation = await _context.Reservations.FindAsync(id);

        if (reservation == null)
        {
            return NotFound(new { message = "Rezerwacja nie została znaleziona" });
        }

        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";

        reservation.CustomerName = request.CustomerName;
        reservation.CustomerEmail = request.CustomerEmail;
        reservation.CustomerPhone = request.CustomerPhone;
        reservation.ReservationDate = request.ReservationDate;
        reservation.ReservationTime = TimeSpan.Parse(request.ReservationTime);
        reservation.NumberOfGuests = request.NumberOfGuests;
        reservation.TableNumber = request.TableNumber;
        reservation.Notes = request.Notes;
        reservation.Status = request.Status;
        reservation.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await LogAction("CRUD", $"Zaktualizowano rezerwację ID: {reservation.Id}", username);

        return Ok(reservation);
    }

    /// <summary>
    /// Usuwa rezerwację
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);

        if (reservation == null)
        {
            return NotFound(new { message = "Rezerwacja nie została znaleziona" });
        }

        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();

        await LogAction("CRUD", $"Usunięto rezerwację ID: {id} ({reservation.CustomerName})", username);

        return NoContent();
    }

    private async Task LogAction(string category, string message, string username)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("LogService");
            await client.PostAsJsonAsync("/api/logs", new
            {
                Category = category,
                Message = message,
                Username = username,
                Timestamp = DateTime.UtcNow
            });
        }
        catch
        {
            // Log service may not be available, ignore errors
        }
    }
}
