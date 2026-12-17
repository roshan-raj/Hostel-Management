using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HostelManagement.Core.Services;
using HostelManagement.Presentation.Services;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>Students page: who lives where, check-in, moving rooms and check-out.</summary>
public sealed partial class StudentsViewModel(StudentService students, RoomService rooms, IDialogService dialogs) : PageViewModel
{
    private bool _suppressEditorOpen;

    public override string Title => "Students";

    public override PageIcon Icon => PageIcon.Students;

    public ObservableCollection<StudentSummary> Students { get; } = [];

    /// <summary>Rooms the student can be put in: rooms with a free bed, plus their current room.</summary>
    public ObservableCollection<RoomSummary> RoomChoices { get; } = [];

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    public partial StudentSummary? SelectedStudent { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CountLabel))]
    public partial int StudentCount { get; set; }

    public string CountLabel => StudentCount == 1 ? "1 student" : $"{StudentCount} students";

    // ---- Editor panel -------------------------------------------------------

    [ObservableProperty]
    public partial bool IsEditorOpen { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EditorTitle), nameof(IsExistingStudent))]
    public partial int? EditingId { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Usn { get; set; } = "";

    [ObservableProperty]
    public partial string Phone { get; set; } = "";

    [ObservableProperty]
    public partial string Email { get; set; } = "";

    [ObservableProperty]
    public partial RoomSummary? Room { get; set; }

    [ObservableProperty]
    public partial bool TakesMess { get; set; } = true;

    public string EditorTitle => EditingId is null ? "Add a student" : Name;

    public bool IsExistingStudent => EditingId is not null;

    public override Task LoadAsync() => RunAsync(async () =>
    {
        var keep = SelectedStudent?.Id;
        var list = await students.ListAsync(SearchText);
        Students.Clear();
        foreach (var student in list)
        {
            Students.Add(student);
        }

        StudentCount = Students.Count;
        _suppressEditorOpen = true;
        SelectedStudent = Students.FirstOrDefault(s => s.Id == keep);
        _suppressEditorOpen = false;
    });

    partial void OnSearchTextChanged(string value) => ReloadSoon();

    partial void OnSelectedStudentChanged(StudentSummary? value)
    {
        if (value is null || _suppressEditorOpen)
        {
            return;
        }

        _ = OpenEditorAsync(value);
    }

    private async Task OpenEditorAsync(StudentSummary? student)
    {
        await RunAsync(async () =>
        {
            await LoadRoomChoicesAsync(student?.RoomId);
            EditingId = student?.Id;
            Name = student?.Name ?? "";
            Usn = student?.Usn ?? "";
            Phone = student?.Phone ?? "";
            Email = student?.Email ?? "";
            TakesMess = student?.TakesMess ?? true;
            Room = RoomChoices.FirstOrDefault(r => r.Id == student?.RoomId);
            IsEditorOpen = true;
            OnPropertyChanged(nameof(EditorTitle));
        });
    }

    private async Task LoadRoomChoicesAsync(int? currentRoomId)
    {
        var all = await rooms.ListAsync();
        RoomChoices.Clear();
        foreach (var room in all.Where(r => r.IsAvailable || r.Id == currentRoomId))
        {
            RoomChoices.Add(room);
        }
    }

    [RelayCommand]
    private async Task NewStudentAsync()
    {
        SelectedStudent = null;
        await OpenEditorAsync(null);
        if (RoomChoices.Count == 0)
        {
            ErrorMessage = "Every room is full. Add a room or free a bed first.";
        }
    }

    [RelayCommand]
    private void CloseEditor()
    {
        IsEditorOpen = false;
        SelectedStudent = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var isNew = EditingId is null;
        var name = Name.Trim();
        var saved = await RunAsync(async () =>
        {
            if (Room is null)
            {
                throw new HostelRuleException("Pick a room for the student.");
            }

            var input = new StudentInput(Name, Usn, Phone, Email, Room.Id, TakesMess);
            if (EditingId is int id)
            {
                await students.UpdateAsync(id, input);
            }
            else
            {
                await students.AddAsync(input);
            }
        }, isNew ? $"{name} moved into room {Room?.Number}." : $"{name} saved.");

        if (saved)
        {
            var message = StatusMessage;
            IsEditorOpen = false;
            SelectedStudent = null;
            await LoadAsync();
            StatusMessage = message;
        }
    }

    [RelayCommand]
    private async Task CheckOutAsync()
    {
        if (EditingId is not int id ||
            !await dialogs.ConfirmAsync("Check out student", $"Remove {Name} from the hostel? Their bed becomes free.", "Remove the student"))
        {
            return;
        }

        var name = Name;
        if (await RunAsync(() => students.DeleteAsync(id), $"{name} checked out."))
        {
            var message = StatusMessage;
            IsEditorOpen = false;
            SelectedStudent = null;
            await LoadAsync();
            StatusMessage = message;
        }
    }
}
