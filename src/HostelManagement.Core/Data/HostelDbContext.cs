using HostelManagement.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HostelManagement.Core.Data;

/// <summary>
/// Entity Framework Core context for the hostel database (a single SQLite file).
/// </summary>
/// <remarks>
/// SQLite replaces the SQL Server LocalDB database the 2018 version needed: it is a
/// single file, needs no server, and works the same on Windows and macOS.
/// All queries go through EF Core, which always sends values as parameters, so the
/// SQL injection holes in the old search boxes can't come back.
/// </remarks>
public class HostelDbContext(DbContextOptions<HostelDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<MessExpense> MessExpenses => Set<MessExpense>();
    public DbSet<AppUser> Users => Set<AppUser>();

    /// <summary>
    /// SQLite has no decimal type and can't sort or sum decimals stored as text,
    /// so money is stored as a whole number of paise (1 rupee = 100 paise).
    /// </summary>
    private static readonly ValueConverter<decimal, long> RupeesAsPaise =
        new(rupees => (long)Math.Round(rupees * 100m, MidpointRounding.AwayFromZero),
            paise => paise / 100m);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(room =>
        {
            room.ToTable("Rooms");
            room.Property(r => r.Number).HasMaxLength(20).IsRequired().UseCollation("NOCASE");
            room.HasIndex(r => r.Number).IsUnique();
            room.Property(r => r.Description).HasMaxLength(200);
            room.Property(r => r.MonthlyRent).HasConversion(RupeesAsPaise);
            room.ToTable(t => t.HasCheckConstraint("CK_Rooms_Capacity", "\"Capacity\" >= 1"));
        });

        modelBuilder.Entity<Student>(student =>
        {
            student.ToTable("Students");
            student.Property(s => s.Name).HasMaxLength(100).IsRequired();
            student.Property(s => s.Usn).HasMaxLength(20).IsRequired().UseCollation("NOCASE");
            student.HasIndex(s => s.Usn).IsUnique();
            student.Property(s => s.Phone).HasMaxLength(20).IsRequired();
            student.Property(s => s.Email).HasMaxLength(254).IsRequired();

            // The old schema used ON DELETE CASCADE, so deleting a room silently deleted
            // every student in it. Restrict makes the database refuse that instead.
            student.HasOne(s => s.Room)
                .WithMany(r => r.Students)
                .HasForeignKey(s => s.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MessExpense>(expense =>
        {
            expense.ToTable("MessExpenses");
            expense.Property(e => e.ItemName).HasMaxLength(100).IsRequired();
            expense.Property(e => e.TotalPrice).HasConversion(RupeesAsPaise);
            expense.HasIndex(e => new { e.Year, e.Month });
            expense.ToTable(t => t.HasCheckConstraint("CK_MessExpenses_Month", "\"Month\" BETWEEN 1 AND 12"));
        });

        modelBuilder.Entity<AppUser>(user =>
        {
            user.ToTable("Users");
            user.Property(u => u.Username).HasMaxLength(50).IsRequired().UseCollation("NOCASE");
            user.HasIndex(u => u.Username).IsUnique();
            user.Property(u => u.PasswordHash).IsRequired();
        });
    }
}
