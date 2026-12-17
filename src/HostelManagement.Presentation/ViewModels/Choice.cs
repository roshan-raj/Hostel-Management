namespace HostelManagement.Presentation.ViewModels;

/// <summary>A value with the text shown for it in a drop-down.</summary>
public sealed record Choice<T>(T Value, string Label)
{
    public override string ToString() => Label;
}
