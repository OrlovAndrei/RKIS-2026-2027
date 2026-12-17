Консольный TodoList на C# с объектной моделью задач, командами, статусами, сохранением данных и Undo/Redo.

## Возможности

* add "текст" и add --multiline создают задачи.
* view, view -a, view -i -s -d выводят таблицу с выбранными колонками.
* read <индекс>, update <индекс> "текст", delete <индекс> работают с задачами.
* status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed> меняет статус.
* undo и redo отменяют и повторяют изменения.
* profile показывает профиль пользователя.
* Данные сохраняются в data/profile.txt и data/todo.csv; многострочный текст экранируется.

## Запуск

dotnet run --project TodoListApp/TodoListApp.csproj

Для завершения используйте команду exit.
