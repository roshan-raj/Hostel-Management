using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HostelManagement.Core.Domain;
using HostelManagement.Core.Services;
using HostelManagement.Presentation.Services;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>Mess page: purchases for a month, the month's total, and who eats in the mess.</summary>
public sealed partial class MessViewModel : PageViewModel
{
    private readonly MessService _mess;
    private readonly StudentService _students;
    private readonly IDialogService _dialogs;
    private bool _suppressEditorOpen;
    private bool _ready;

    public MessViewModel(MessService mess, StudentService students, IDialogService dialogs, TimeProvider clock)
    {
        _mess = mess;
        _students = students;
        _dialogs = dialogs;

        var today = clock.GetLocalNow();
        Years = [.. Enumerable.Range(today.Year - 4, 5).Reverse()];
        SelectedYear = today.Year;
        SelectedMonth = Months[today.Month - 1];
        _ready = true; // From here on, changing the month or year reloads the list.
    }

    public override string Title => "Mess";

    public override PageIcon Icon => PageIcon.Mess;

    public IReadOnlyList<int> Years { get; }

    public IReadOnlyList<Choice<int>> Months => Labels.Months;

    public ObservableCollection<MessExpense> Expenses { get; } = [];

    public ObservableCollection<StudentSummary> MessStudents { get; } = [];

    [ObservableProperty]
    public partial int SelectedYear { get; set; }

    [ObservableProperty]
    public partial Choice<int> SelectedMonth { get; set; }

    [ObservableProperty]
    public partial decimal MonthTotal { get; set; }

    [ObservableProperty]
    public partial MessExpense? SelectedExpense { get; set; }

    /// <summary>Total spend divided by students on the mess, a rough cost per head.</summary>
    [ObservableProperty]
    public partial decimal CostPerStudent { get; set; }

    // ---- Editor panel -------------------------------------------------------

    [ObservableProperty]
    public partial bool IsEditorOpen { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EditorTitle), nameof(IsExistingExpense))]
    public partial int? EditingId { get; set; }

    [ObservableProperty]
    public partial string ItemName { get; set; } = "";

    [ObservableProperty]
    public partial string QuantityText { get; set; } = "";

    [ObservableProperty]
    public partial string TotalPriceText { get; set; } = "";

    public string EditorTitle => EditingId is null ? "Add a purchase" : "Edit purchase";

    public bool IsExistingExpense => EditingId is not null;

    public override Task LoadAsync() => RunAsync(async () =>
    {
        var month = SelectedMonth.Value;
        var list = await _mess.ListAsync(SelectedYear, month);
        Expenses.Clear();
        foreach (var expense in list)
        {
            Expenses.Add(expense);
        }

        MonthTotal = list.Sum(e => e.TotalPrice);

        var eaters = await _students.ListAsync(onlyMess: true);
        MessStudents.Clear();
        foreach (var student in eaters)
        {
            MessStudents.Add(student);
        }

        CostPerStudent = MessStudents.Count == 0 ? 0 : Math.Round(MonthTotal / MessStudents.Count, 0);
        _suppressEditorOpen = true;
        SelectedExpense = null;
        _suppressEditorOpen = false;
    });

    partial void OnSelectedYearChanged(int value)
    {
        if (_ready)
        {
            _ = LoadAsync();
        }
    }

    partial void OnSelectedMonthChanged(Choice<int> value)
    {
        if (_ready)
        {
            _ = LoadAsync();
        }
    }

    partial void OnSelectedExpenseChanged(MessExpense? value)
    {
        if (value is null || _suppressEditorOpen)
        {
            return;
        }

        EditingId = value.Id;
        ItemName = value.ItemName;
        QuantityText = value.Quantity.ToString(System.Globalization.CultureInfo.CurrentCulture);
        TotalPriceText = Parse.Money(value.TotalPrice);
        ErrorMessage = "";
        IsEditorOpen = true;
    }

    [RelayCommand]
    private void NewExpense()
    {
        SelectedExpense = null;
        EditingId = null;
        ItemName = "";
        QuantityText = "1";
        TotalPriceText = "";
        ErrorMessage = "";
        IsEditorOpen = true;
    }

    [RelayCommand]
    private void CloseEditor()
    {
        IsEditorOpen = false;
        SelectedExpense = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var month = Labels.Month(SelectedMonth.Value);
        var saved = await RunAsync(async () =>
        {
            // Purchases are booked against the month shown at the top of the page.
            var input = new MessExpenseInput(
                ItemName,
                Parse.WholeNumber(QuantityText, "Quantity"),
                Parse.Money(TotalPriceText, "Total price"),
                SelectedYear,
                SelectedMonth.Value);

            if (EditingId is int id)
            {
                await _mess.UpdateAsync(id, input);
            }
            else
            {
                await _mess.AddAsync(input);
            }
        }, $"{ItemName.Trim()} saved under {month} {SelectedYear}.");

        if (saved)
        {
            var message = StatusMessage;
            IsEditorOpen = false;
            await LoadAsync();
            StatusMessage = message;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (EditingId is not int id ||
            !await _dialogs.ConfirmAsync("Delete purchase", $"Delete {ItemName} from the mess accounts?", "Delete the purchase"))
        {
            return;
        }

        var item = ItemName;
        if (await RunAsync(() => _mess.DeleteAsync(id), $"{item} deleted."))
        {
            var message = StatusMessage;
            IsEditorOpen = false;
            await LoadAsync();
            StatusMessage = message;
        }
    }
}
