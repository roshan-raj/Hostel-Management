using HostelManagement.Core.Data;
using HostelManagement.Core.Security;
using HostelManagement.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task New_database_has_no_users_so_setup_runs()
    {
        await using var db = await TestDatabase.CreateAsync();
        Assert.False(await db.Auth.HasAnyUserAsync());
    }

    [Fact]
    public async Task Password_is_stored_hashed_not_as_typed()
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Auth.CreateUserAsync("warden", "correct horse");

        await using var context = db.Factory.CreateDbContext();
        var stored = await context.Users.SingleAsync();
        Assert.DoesNotContain("correct horse", stored.PasswordHash, StringComparison.Ordinal);
        Assert.StartsWith("PBKDF2-SHA256$", stored.PasswordHash, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sign_in_works_only_with_the_right_password()
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Auth.CreateUserAsync("warden", "correct horse");

        Assert.NotNull(await db.Auth.SignInAsync("Warden", "correct horse"));
        Assert.Null(await db.Auth.SignInAsync("warden", "Correct horse"));
        Assert.Null(await db.Auth.SignInAsync("nobody", "correct horse"));
        Assert.Null(await db.Auth.SignInAsync("warden' --", "anything"));
    }

    [Fact]
    public async Task Short_passwords_are_refused()
    {
        await using var db = await TestDatabase.CreateAsync();
        await Assert.ThrowsAsync<HostelRuleException>(() => db.Auth.CreateUserAsync("warden", "1234"));
    }

    [Fact]
    public async Task Change_password_needs_the_current_one()
    {
        await using var db = await TestDatabase.CreateAsync();
        var user = await db.Auth.CreateUserAsync("warden", "first password");

        await Assert.ThrowsAsync<HostelRuleException>(
            () => db.Auth.ChangePasswordAsync(user.Id, "wrong guess", "second password"));

        await db.Auth.ChangePasswordAsync(user.Id, "first password", "second password");
        Assert.Null(await db.Auth.SignInAsync("warden", "first password"));
        Assert.NotNull(await db.Auth.SignInAsync("warden", "second password"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("plain-text-password")]
    [InlineData("PBKDF2-SHA256$abc$xyz$123")]
    [InlineData("PBKDF2-SHA256$1000$!!notbase64$AAAA")]
    public void Malformed_hashes_never_verify(string stored) =>
        Assert.False(PasswordHasher.Verify("plain-text-password", stored));

    [Fact]
    public async Task Demo_data_seeds_once()
    {
        await using var db = await TestDatabase.CreateAsync();
        var today = new DateOnly(2026, 12, 17);
        await DemoData.SeedAsync(db.Factory, db.Auth, today);
        await DemoData.SeedAsync(db.Factory, db.Auth, today);

        Assert.Equal(8, (await db.Rooms.ListAsync()).Count);
        Assert.Equal(15, (await db.Students.ListAsync()).Count);
        Assert.NotNull(await db.Auth.SignInAsync(DemoData.Username, DemoData.Password));
        Assert.All(await db.Rooms.ListAsync(), r => Assert.True(r.FreeBeds >= 0));
    }
}
