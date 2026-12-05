# TodoListApp

Console application built with C# and modern top-level statements.

## Available Commands

* `help` - list of all available commands
* `profile` - display user profile data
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
