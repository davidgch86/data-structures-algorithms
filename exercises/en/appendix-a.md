# Appendix A: Guided Final Project — ideas for going further

Start from the guided solution in `python/src/dsa/appendix_a/` or `csharp/src/AppendixA/`.

If you want to take the project further, here are some ideas, from least to most effort. They're open-ended projects, so there's no single solution in the repository.

1. **A console menu.** Write a loop that asks for a username and password, shows the menu for that role, and calls the methods of `Clinic`. Save with `save` / `Save` on exit.
2. **Meal plans.** Add a weekly plan for each client (meals, portions, and recipes for each day). Which structure would you use to quickly find the plan in effect on a given date?
3. **Reports.** Export the list of users and a client's history to CSV (the `csv` module / `StreamWriter`), which opens in Excel.
4. **Reminders.** Use a priority queue (chapter 12) to give notice of the soonest appointments first.
5. **A graphical interface.** Build screens on top of the same `Clinic` class: with Textual, or a web application with FastAPI / Avalonia, .NET MAUI, or ASP.NET Core.
6. **A database.** Replace the JSON file with SQLite (`sqlite3` / `Microsoft.Data.Sqlite`) and compare what changes in the code.
