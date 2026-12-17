using HostelManagement.Core.Data;
using HostelManagement.Core.Security;
using HostelManagement.Core.Services;
using HostelManagement.Presentation.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HostelManagement.Presentation.Services;

/// <summary>
/// Start-up wiring shared by both apps: opens (or creates) the database, registers
/// the services and view models, and seeds demo data when asked.
/// </summary>
public static class AppServices
{
    /// <param name="options">Parsed command line.</param>
    /// <param name="addPlatformServices">
    /// Registers the app's own pieces, at least an <see cref="IDialogService"/>.
    /// </param>
    public static async Task<ServiceProvider> BuildAsync(AppOptions options, Action<IServiceCollection> addPlatformServices)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(addPlatformServices);

        var dbFactory = HostelDbContextFactory.ForFile(options.DatabasePath);
        await HostelDatabase.MigrateAsync(dbFactory);

        var collection = new ServiceCollection()
            .AddSingleton(options)
            .AddSingleton(TimeProvider.System)
            .AddSingleton(dbFactory)
            .AddSingleton<IDbContextFactory<HostelDbContext>>(dbFactory)
            .AddSingleton<PasswordHasher>()
            .AddSingleton<AuthService>()
            .AddSingleton<RoomService>()
            .AddSingleton<StudentService>()
            .AddSingleton<MessService>()
            .AddSingleton<DashboardService>()
            // View models are created fresh for each window, so a sign-out starts clean.
            .AddTransient<SignInViewModel>()
            .AddTransient<MainViewModel>()
            .AddTransient<DashboardViewModel>()
            .AddTransient<RoomsViewModel>()
            .AddTransient<StudentsViewModel>()
            .AddTransient<MessViewModel>();
        addPlatformServices(collection);
        var services = collection.BuildServiceProvider();

        if (options.Demo)
        {
            await DemoData.SeedAsync(
                dbFactory,
                services.GetRequiredService<AuthService>(),
                DateOnly.FromDateTime(DateTime.Today));
        }

        return services;
    }
}
