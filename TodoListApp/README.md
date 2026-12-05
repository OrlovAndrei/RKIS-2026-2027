* # TodoListApp

Console application built with C# and modern top-level statements.

## Available Commands

* `help` - list of all available commands
* `profile` - display user profile data
* `add "text"` - add a new task to the list (sets status to undone and records creation date)
* `view` - show all tasks with index, text, status, and last modified date
* `done <idx>` - mark a task as completed and update its date
* `update <idx> "new_text"` - update the text of an existing task and refresh its date
* `delete <idx>` - delete a task by index and shift remaining tasks
* `exit` - exit the application
