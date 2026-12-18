# Memory Cards

A memory card matching game for the **Görsel Programlama (Visual Programming) 2026-2027 Fall term project assignment**, built with **C# / .NET Framework 4.7.2 Windows Forms** and **SQL Server (LocalDB)**.

## How to run

1. Open `MemoryCards.sln` in Visual Studio 2019/2022.
2. Make sure **SQL Server LocalDB** is installed (it ships with Visual Studio by default).
3. Press **F5**. The application creates the `MemoryCardsDb` database and its tables automatically on first start.

If you use a full SQL Server instance instead of LocalDB, change the connection string in `src/MemoryCards/App.config`.

The manual schema script is in [database/create_tables.sql](database/create_tables.sql) (optional, the app does this itself).

## Requirements coverage

| Requirement | Where it is implemented |
|---|---|
| User registration & sign in | `RegisterForm`, `LoginForm`, `UserRepository` (SHA-256 hashed passwords, parameterized queries) |
| Level & score system | `GameForm` - Level 1: 4x4 board (8 pairs), Level 2: 6x6 board (18 pairs); score = base points − extra-move penalty − time penalty |
| SQL Server database | `Database`, `GameRepository` (SQL Server LocalDB, auto-created schema) |
| At least 4 forms with data exchange | `LoginForm`, `RegisterForm`, `MainMenuForm`, `GameForm`, `StatsForm` |
| Menu usage | `MenuStrip` on `MainMenuForm` (Game / Statistics menus, keyboard shortcuts) and on `GameForm` (Restart / Back to Menu / Exit) |
| File operations | `FileService` - writes every finished game to `data/results.csv` and stores the last username in `data/last_user.txt`; `StatsForm` reads the CSV back |
| Chart usage | `StatsForm` - line chart (`System.Windows.Forms.DataVisualization.Charting.Chart`) of the last 10 game scores + `DataGridView` with details |

## Forms and data exchange

1. `LoginForm` → `MainMenuForm`: the logged-in `User` object is passed to the main menu constructor.
2. `MainMenuForm` → `GameForm`: the `User` object and the chosen level number are passed to the game.
3. `GameForm` → `MainMenuForm`: when the level is completed, `GameForm` raises the `GameFinished` event with a `GameResult`; the main menu receives it and refreshes best/last score labels.
4. `MainMenuForm` → `StatsForm`: the `User` object is passed to the statistics window, which loads that player's results from the database and the data file.
5. `RegisterForm` → `LoginForm`: the new username is returned through the `CreatedUsername` property after a successful registration.

## Project structure

```
MemoryCards.sln
database/create_tables.sql        - optional manual schema script
src/MemoryCards/
    Program.cs                    - entry point, ensures the database exists
    Data/                         - database + file access layer
    Forms/                        - the five Windows Forms (UI + logic)
    Models/                       - User, GameResult
```

## Scoring

- Level 1 base: 1000 points, Level 2 base: 2000 points.
- Every move beyond the minimum (one move per pair) costs 25 points.
- Every elapsed second costs 5 points.
- The score never goes below 0 and is stored in SQL Server and in `results.csv`.
