using System.IO;
using HostelManagement.Core.Data;

namespace HostelManagement.Presentation.Services;

/// <summary>Command-line switches. See "Running" in the README.</summary>
/// <param name="DatabasePath">SQLite file to open.</param>
/// <param name="Demo">Use a throwaway database filled with sample data.</param>
/// <param name="SnapshotFolder">Render each screen to a PNG in this folder, then exit (implies demo).</param>
public sealed record AppOptions(string DatabasePath, bool Demo, string? SnapshotFolder)
{
    public static AppOptions Parse(IReadOnlyList<string> args)
    {
        string? database = null;
        string? snapshots = null;
        var demo = false;

        for (var i = 0; i < args.Count; i++)
        {
            switch (args[i])
            {
                case "--demo":
                    demo = true;
                    break;
                case "--database" when i + 1 < args.Count:
                    database = args[++i];
                    break;
                case "--snapshots" when i + 1 < args.Count:
                    snapshots = args[++i];
                    demo = true;
                    break;
            }
        }

        // The demo database lives in the temp folder so it can never mix with real data.
        database ??= demo
            ? Path.Combine(Path.GetTempPath(), "HostelManagement-demo", "hostel-demo.db")
            : HostelDatabase.DefaultPath;

        return new AppOptions(database, demo, snapshots);
    }
}
