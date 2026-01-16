using RestaurantCRM.Core.Models;

namespace RestaurantCRM.Core.Data;

public static class DbSeeder
{
    public static void Seed(CoreDbContext context)
    {
        if (context.Reservations.Any())
            return;

        var reservations = new List<Reservation>
        {
            new Reservation
            {
                CustomerName = "Jan Kowalski",
                CustomerEmail = "jan.kowalski@email.com",
                CustomerPhone = "123456789",
                ReservationDate = DateTime.UtcNow.Date.AddDays(1),
                ReservationTime = new TimeSpan(18, 0, 0),
                NumberOfGuests = 4,
                TableNumber = 5,
                Notes = "Stolik przy oknie",
                Status = "Confirmed",
                CreatedBy = "system",
                CreatedAt = DateTime.UtcNow
            },
            new Reservation
            {
                CustomerName = "Anna Nowak",
                CustomerEmail = "anna.nowak@email.com",
                CustomerPhone = "987654321",
                ReservationDate = DateTime.UtcNow.Date.AddDays(2),
                ReservationTime = new TimeSpan(19, 30, 0),
                NumberOfGuests = 2,
                TableNumber = 3,
                Notes = null,
                Status = "Pending",
                CreatedBy = "system",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Reservations.AddRange(reservations);
        context.SaveChanges();
    }
}
