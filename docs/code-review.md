# Code review of the 2018 app

Findings from reviewing the original WinForms app (now in [`legacy/`](../legacy)),
and how the rebuild handles each one.

| # | Problem in the 2018 code | Where | Fixed in the rebuild by |
| --- | --- | --- | --- |
| 1 | **SQL injection.** The three live search boxes build SQL by string concatenation with whatever was typed. | `hmClass/hostelClass.cs` | EF Core LINQ queries only, with parameters. `Search.ContainsPattern` also escapes `%`, `_` and `\` so they're matched literally. |
| 2 | **Passwords stored in plain text** and compared in SQL. | `hm_login` table, `login.cs` | PBKDF2-SHA256 hashes with a random salt and 600,000 iterations (`Security/PasswordHasher.cs`), compared in constant time. The first run asks you to create your own account; there is no built-in default password. |
| 3 | **Form validation used `\|\|` instead of `&&`**, so most empty fields slipped through. | `hostel_btn.cs`, `student_btn.cs`, `mess_btn.cs` | All checks live in the services (`Services/Check.cs`) and are tested. |
| 4 | **Student name search never ran.** Its handler wasn't wired to the text box, and its SQL was a cross join. | `student_btn.cs` | `StudentService.ListAsync` with a proper join on room. |
| 5 | **A student could be added to a full room.** | `student_btn.cs` | `StudentService.AddAsync` checks free beds inside a transaction. |
| 6 | **A student couldn't change rooms.** | `student_btn.cs` | `StudentService.UpdateAsync` supports moving rooms, with the same free-bed check. |
| 7 | **Deleting a room silently deleted its students.** | `hostel_btn.cs` | The foreign key is `Restrict` and `RoomService.DeleteAsync` refuses an occupied room with a clear message. |
| 8 | **Lowering a room's capacity below its occupants** gave negative free beds. | `hostel_btn.cs` | `RoomService.UpdateAsync` refuses it. |
| 9 | **Database connections left open** after delete and update. | `room_delete`, `student_update`, `student_delete` | `IDbContextFactory` with `await using` per operation. |
| 10 | **Closing the main window didn't exit**, because the hidden login form kept the process alive. | `login.cs` | `ShutdownMode=OnLastWindowClose` and `WindowNavigator` closes the old window after showing the next. |
| 11 | **Numbers stored as `varchar`**, so rent, quantities and prices couldn't be summed or sorted, and months sorted alphabetically. | `Database/*.sql` | Proper types. Money is `decimal` in code and whole paise in SQLite; months are numbers 1–12 with a check constraint. |
| 12 | **`bin/` and `obj/` committed** to git. | repo root | Removed, and a standard .NET `.gitignore` added. |
| 13 | **.NET Framework 4.6 is out of support.** | `HostelManagement.csproj` | .NET 10 (LTS). |
| 14 | **README pointed at an old username** and at `.mdf`/`.ldf` files that were never in the repo. | `README.md` | Rewritten. The app now creates its own database on first run. |

## Secrets

I searched the full git history for passwords, connection strings with credentials
and keys. None were found: the old connection string used Windows (integrated)
authentication against LocalDB.
