# Coding Time Tracker

A menu-driven console app for recording and reviewing coding time. Sessions can be entered manually or measured with the stopwatch, and are saved in a local SQLite database.

## Requirements

- The .NET 10 SDK
- A terminal (the app uses an interactive console menu)

Check that the SDK is installed:

```powershell
dotnet --version
```

The reported version should be 10.0 or later.

## Run the app

From the repository root, enter the application directory and start it:

```powershell
cd .\kollyaz.CodingTracker
dotnet run
```

The first run restores NuGet dependencies, builds the project, creates the `CodingSessions` table if needed, and opens the menu. The SQLite database is created as `CodingTimeTracker.db` in the current working directory. Running the commands above keeps that file in the application directory.

To change the database location, update the
`ConnectionStrings:DefaultConnection` value in `appsettings.json`. Relative
database paths are resolved from the directory in which the app is launched.

## Using the app

Choose an action from the interactive menu:

- **Add Coding Session** — enter a start and end date/time.
- **Start Stopwatch** — time a session; press any key to stop, then confirm whether to save it.
- **View Coding Sessions** — show all sessions or filter by day, week, or year, then sort oldest-first or newest-first.
- **Update Coding Session** — select a saved session and replace its times.
- **Delete Coding Session** — select a session and confirm its deletion.
- **Exit** — close the app.

Manually entered dates and times use `dd/MM/yyyy HH:mm` (for example,
`10/12/2026 14:30`). Dates used for filters use `dd/MM/yyyy`. The week filter starts on Monday. Session durations are calculated from the start and end times.

## How it works

At startup, `Program.cs` reads the connection string, registers the app components with dependency injection, initializes the SQLite table, and starts the menu. `UserInterface` presents the choices using Spectre.Console and routes each selection to `CodingController`.

The controller handles the interactive workflows. It validates date/time input through `DateTimeHelper`, creates or updates `CodingSession` objects, and uses `CodingStopwatch` for live timing. Database access is behind `ICodingRepository`: 
`CodingRepository` uses Dapper and Microsoft.Data.Sqlite to perform CRUD operations, while `CodingSessionFilter` applies date ranges and sorting for the view. The database schema is created automatically on startup; The database file persists between runs.

## Architecture choices

This is a small console application, so the code uses a straightforward
layered structure rather than introducing a web framework or a larger
architectural pattern:

- The **console UI** owns prompts and display.
- The **controller** coordinates user actions and application workflows.
- The **repository interface** separates those workflows from SQLite access.
- **SQLite** keeps session data local without requiring a separate database server; 
**Dapper** provides direct, parameterized SQL with little infrastructure.
- **Dependency injection** wires the UI, controller, and repository together and makes the repository replaceable in tests.
- Small helpers and a stopwatch service keep date handling, filtering, and
  elapsed-time measurement out of the menu code.

## Tests

Run the test project from the application directory:

```powershell
dotnet test .\CodingTracker.Tests\CodingTracker.Tests.csproj
```

The tests cover repository behavior, session filtering, and date/time helper
behavior. A fake repository is available so workflows can be exercised without
depending on a real database.

## Development reflection

Building this project gave me practical experience turning an idea into a working application. I learned to break the work into smaller steps, solve problems as they came up, and improve the result through iteration.

I also became more aware of the SOLID principles and how they can guide software design. Keeping responsibilities focused, making components easier to extend, and reducing unnecessary dependencies can make a project easier to understand and maintain. Applying these ideas helped me think more carefully about how the parts of the application fit together, and where the design could improve.

Overall, this project strengthened my confidence as a developer and gave me a useful foundation for future work.
