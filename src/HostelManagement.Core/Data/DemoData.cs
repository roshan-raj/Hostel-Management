using HostelManagement.Core.Domain;
using HostelManagement.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Data;

/// <summary>
/// Sample rooms, students and mess expenses for trying the app out and for the
/// README screenshots. Only ever written into the separate demo database
/// (see the <c>--demo</c> switch in the README), never into real data.
/// </summary>
public static class DemoData
{
    public const string Username = "warden";

    /// <summary>Password of the demo account. Only exists in the throwaway demo database.</summary>
    public const string Password = "demo-password";

    public static async Task SeedAsync(HostelDbContextFactory factory, AuthService auth, DateOnly today, CancellationToken ct = default)
    {
        await using (var db = factory.CreateDbContext())
        {
            if (await db.Rooms.AnyAsync(ct))
            {
                return; // Already seeded.
            }

            var rooms = new[]
            {
                Room("101", RoomType.NonAc, 3, 4500, "Ground floor, near the reading room"),
                Room("102", RoomType.NonAc, 3, 4500, "Ground floor, garden side"),
                Room("103", RoomType.Ac, 2, 7500, "Ground floor, attached bathroom"),
                Room("201", RoomType.Ac, 2, 7500, "First floor, balcony"),
                Room("202", RoomType.NonAc, 4, 4000, "First floor, corner room"),
                Room("203", RoomType.Ac, 1, 9000, "First floor, single room"),
                Room("301", RoomType.NonAc, 4, 4000, "Second floor"),
                Room("302", RoomType.Ac, 2, 7500, "Second floor, attached bathroom"),
            };
            db.Rooms.AddRange(rooms);

            string[] names =
            [
                "Aarav Sharma", "Diya Nair", "Ishaan Rao", "Kavya Menon", "Rohan Gowda",
                "Ananya Iyer", "Vikram Shetty", "Meera Kulkarni", "Arjun Hegde", "Sneha Patil",
                "Nikhil Bhat", "Pooja Reddy", "Karthik Naik", "Lakshmi Pai", "Siddharth Joshi",
            ];
            int[] roomFor = [0, 0, 0, 1, 1, 2, 2, 3, 4, 4, 4, 5, 6, 7, 7];
            for (var i = 0; i < names.Length; i++)
            {
                var first = names[i].Split(' ')[0].ToLowerInvariant();
                db.Students.Add(new Student
                {
                    Name = names[i],
                    Usn = $"4SF22CS{101 + i:000}",
                    Phone = $"+91 98450 {12340 + (i * 7):00000}",
                    Email = $"{first}@example.edu",
                    TakesMess = i % 4 != 3,
                    Room = rooms[roomFor[i]],
                });
            }

            var thisMonth = today;
            var lastMonth = today.AddMonths(-1);
            (string Item, int Qty, decimal Price, DateOnly When)[] expenses =
            [
                ("Rice (25 kg bags)", 6, 8400, thisMonth),
                ("Toor dal (kg)", 30, 4350, thisMonth),
                ("Vegetables", 1, 6200, thisMonth),
                ("Milk (litres)", 240, 13200, thisMonth),
                ("Cooking gas cylinders", 3, 5700, thisMonth),
                ("Rice (25 kg bags)", 6, 8250, lastMonth),
                ("Vegetables", 1, 5900, lastMonth),
                ("Milk (litres)", 250, 13750, lastMonth),
            ];
            foreach (var (item, qty, price, when) in expenses)
            {
                db.MessExpenses.Add(new MessExpense
                {
                    ItemName = item, Quantity = qty, TotalPrice = price, Year = when.Year, Month = when.Month,
                });
            }

            await db.SaveChangesAsync(ct);
        }

        if (!await auth.HasAnyUserAsync(ct))
        {
            await auth.CreateUserAsync(Username, Password, ct);
        }
    }

    private static Room Room(string number, RoomType type, int capacity, decimal rent, string description) =>
        new() { Number = number, Type = type, Capacity = capacity, MonthlyRent = rent, Description = description };
}
