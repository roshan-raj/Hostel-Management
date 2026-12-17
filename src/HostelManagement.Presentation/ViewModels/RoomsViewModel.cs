using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HostelManagement.Core.Domain;
using HostelManagement.Core.Services;
using HostelManagement.Presentation.Services;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>Rooms page: searchable list on the left, add/edit panel on the right.</summary>
public sealed partial class RoomsViewModel(RoomService rooms, IDialogService dialogs) : PageViewModel
{
    public override string Title => "Rooms";

    public override PageIcon Icon => PageIcon.Rooms;

    public ObservableCollection<RoomSummary> Rooms { get; } = [];

    public IReadOnlyList<Choice<RoomType>> RoomTypes => Labels.RoomTypes;

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    public partial bool OnlyAvailable { get; set; }

    [ObservableProperty]
    public partial RoomSummary? SelectedRoom { get; set; }

    // ---- Editor panel -------------------------------------------------------

    [ObservableProperty]
    public partial bool IsEditorOpen { get; set; }

    /// <summary>Id of the room being edited, or null when adding a new one.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EditorTitle), nameof(IsExistingRoom))]
    public partial int? EditingId { get; set; }

    [ObservableProperty]
    public partial string RoomNumber { get; set; } = "";

    [ObservableProperty]
    public partial Choice<RoomType> SelectedType { get; set; } = Labels.RoomTypes[0];

    [ObservableProperty]
    public partial string CapacityText { get; set; } = "";

    [ObservableProperty]
    public partial string RentText { get; set; } = "";

    [ObservableProperty]
    public partial string Description { get; set; } = "";

    [ObservableProperty]
    public partial string OccupancyNote { get; set; } = "";

    public string EditorTitle => EditingId is null ? "New room" : $"Room {RoomNumber}";

    public bool IsExistingRoom => EditingId is not null;

    public override Task LoadAsync() => RunAsync(async () =>
    {
        var keep = SelectedRoom?.Id;
        var list = await rooms.ListAsync(SearchText, OnlyAvailable);
        Rooms.Clear();
        foreach (var room in list)
        {
            Rooms.Add(room);
        }

        // Keep the same row selected after a reload without reopening the editor.
        _suppressEditorOpen = true;
        SelectedRoom = Rooms.FirstOrDefault(r => r.Id == keep);
        _suppressEditorOpen = false;
    });

    private bool _suppressEditorOpen;

    partial void OnSearchTextChanged(string value) => ReloadSoon();

    partial void OnOnlyAvailableChanged(bool value) => _ = LoadAsync();

    partial void OnSelectedRoomChanged(RoomSummary? value)
    {
        if (value is null || _suppressEditorOpen)
        {
            return;
        }

        EditingId = value.Id;
        RoomNumber = value.Number;
        SelectedType = RoomTypes.First(t => t.Value == value.Type);
        CapacityText = value.Capacity.ToString(System.Globalization.CultureInfo.CurrentCulture);
        RentText = Parse.Money(value.MonthlyRent);
        Description = value.Description;
        OccupancyNote = value.Occupied == 0
            ? "Nobody lives here yet."
            : $"{value.Occupied} of {value.Capacity} beds taken.";
        ErrorMessage = "";
        IsEditorOpen = true;
        OnPropertyChanged(nameof(EditorTitle));
    }

    [RelayCommand]
    private void NewRoom()
    {
        SelectedRoom = null;
        EditingId = null;
        RoomNumber = "";
        SelectedType = RoomTypes[0];
        CapacityText = "2";
        RentText = "";
        Description = "";
        OccupancyNote = "";
        ErrorMessage = "";
        IsEditorOpen = true;
    }

    [RelayCommand]
    private void CloseEditor()
    {
        IsEditorOpen = false;
        SelectedRoom = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var isNew = EditingId is null;
        var saved = await RunAsync(async () =>
        {
            var input = new RoomInput(
                RoomNumber,
                SelectedType.Value,
                Parse.WholeNumber(CapacityText, "Number of beds"),
                Parse.Money(RentText, "Rent"),
                Description);

            if (EditingId is int id)
            {
                await rooms.UpdateAsync(id, input);
            }
            else
            {
                await rooms.AddAsync(input);
            }
        }, isNew ? $"Room {RoomNumber.Trim()} added." : $"Room {RoomNumber.Trim()} saved.");

        if (saved)
        {
            var message = StatusMessage;
            IsEditorOpen = false;
            SelectedRoom = null;
            await LoadAsync();
            StatusMessage = message;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (EditingId is not int id ||
            !await dialogs.ConfirmAsync("Delete room", $"Delete room {RoomNumber}? This can't be undone.", "Delete the room"))
        {
            return;
        }

        var number = RoomNumber;
        if (await RunAsync(() => rooms.DeleteAsync(id), $"Room {number} deleted."))
        {
            var message = StatusMessage;
            IsEditorOpen = false;
            SelectedRoom = null;
            await LoadAsync();
            StatusMessage = message;
        }
    }
}
