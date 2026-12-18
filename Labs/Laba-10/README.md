# TodoList — лабораторная работа 10

Автор: Пузаков.

Консольное приложение C# для списка задач. Запуск: `dotnet run --project TodoList.csproj`.
Индексы задач начинаются с 0.

Команды: `help`, `profile`, `add "текст"`, `add --multiline` (или `-m`, ввод до `!end`),
`view` (флаги `-i`, `-s`, `-d`, `-a` и длинные формы), `read <индекс>`,
`update <индекс> "текст"`, `delete <индекс>`, `exit`.

Команды реализуют интерфейс ICommand и создаются через CommandParser.
Команда `status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed>` меняет статус.
Профиль и задачи сохраняются в `data/profile.txt` и `data/todo.csv` рядом с программой.
Команды `undo` и `redo` отменяют и повторяют действия в пределах текущего запуска.
