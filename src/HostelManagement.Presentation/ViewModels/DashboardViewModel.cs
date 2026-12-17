using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using HostelManagement.Core.Services;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>Home page: headline numbers and rooms with free beds.</summary>
public sealed partial class DashboardViewModel(DashboardService dashboard, RoomService rooms, TimeProvider clock) : PageViewModel
{
    public override string Title => "Dashboard";

    public override PageIcon Icon => PageIcon.Dashboard;

    [ObservableProperty]
    public partial DashboardStats? Stats { get; set; }

    public ObservableCollection<RoomSummary> RoomsWithSpace { get; } = [];

    public string CurrentMonth => clock.GetLocalNow().ToString("MMMM yyyy", System.Globalization.CultureInfo.CurrentCulture);

    public override Task LoadAsync() => RunAsync(async () =>
    {
        Stats = await dashboard.GetAsync();
        var available = await rooms.ListAsync(onlyAvailable: true);
        RoomsWithSpace.Clear();
        foreach (var room in available.OrderByDescending(r => r.FreeBeds).Take(6))
        {
            RoomsWithSpace.Add(room);
        }
    });
}
