# TodoListApp

Console application built with C# using Object-Oriented Programming (OOP) principles.

## Project Architecture

* `Program.cs` - entry point and command-line interface loop
* `Profile.cs` - manages user profile data (`FirstName`, `LastName`, `BirthYear`) and age calculation
* `TodoItem.cs` - represents a single task with text, completion status, last update timestamp, and formatting methods
* `TodoList.cs` - encapsulates a dynamically resizing array of `TodoItem` objects and provides CRUD and table-view operations

## Available Commands

* `help` - list of all available commands
* `profile` - display user profile data (`Name Surname, возраст N`)
* `add "text"` - add a single-line task to the list
* `add --multiline` / `add -m` - enter multi-line mode to add a task across multiple lines (finish input with `!end`)
* `view [flags]` - display tasks in a formatted table (truncates text to 30 characters). Supported flags (can be combined, e.g., `-is`):
  * `-i`, `--index` - show task index
  * `-s`, `--status` - show completion status
  * `-d`, `--update-date` - show last modified date
  * `-a`, `--all` - show all columns
* `read <idx>` - display full text, status, and last modified date of a specific task
* `done <idx>` - mark a task as completed and update its date
* `update <idx> "new_text"` - update the text of an existing task and refresh its date
* `delete <idx>` - delete a task by index and shift remaining tasks
* `exit` - exit the application
