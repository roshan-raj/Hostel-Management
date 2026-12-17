# Legacy app (2018)

This folder keeps the original Hostel Management app exactly as it was written in
2018, for reference. It is **not** built by the new solution.

- C# WinForms on .NET Framework 4.6
- SQL Server LocalDB, schema in `Database/*.sql`
- Forms: `login`, `welcome`, `hostel_btn` (rooms), `student_btn`, `mess_btn`
- Data access in `hmClass/hostelClass.cs`

To open it you need Visual Studio with the .NET Framework 4.6 targeting pack and
SQL Server LocalDB. It has known security bugs (SQL injection, plain-text
passwords), so don't use it with real data. See
[docs/code-review.md](../docs/code-review.md) for the full list and how the new
app fixes each one.

The `bin/` and `obj/` build folders that used to be committed here were removed.
