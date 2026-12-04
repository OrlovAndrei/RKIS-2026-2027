# TodoListApp

Консольное приложение для управления списком задач, построенное в объектно-ориентированном стиле с использованием паттерна «Команда» (Command).

## Структура проекта

- `Profile` (`Profile.cs`) — хранит данные пользователя (`FirstName`, `LastName`, `BirthYear`) и формирует строку профиля через `GetInfo()`.
- `TodoItem` (`TodoItem.cs`) — модель задачи (`Text`, `IsDone`, `LastUpdate`) с методами `MarkDone()`, `UpdateText()`, `GetShortInfo()`, `GetFullInfo()`.
- `TodoList` (`TodoList.cs`) — управляет массивом задач (`Add()`, `Delete()`, `View()`, `GetItem()`, приватный `IncreaseArray()`).
- `ICommand` (`ICommand.cs`) — интерфейс команды с методом `Execute()`.
- `Commands/` — реализации команд (`AddCommand`, `ViewCommand`, `ReadCommand`, `DoneCommand`, `DeleteCommand`, `UpdateCommand`, `ProfileCommand`, `HelpCommand`, `ExitCommand`, `InvalidCommand`).
- `CommandParser` (`CommandParser.cs`) — статический класс с методом `Parse(string inputString, TodoList todoList, Profile profile)` для разбора команд, флагов и аргументов.
- `Program.cs` — точка входа и главный цикл: чтение ввода, разбор через `CommandParser.Parse()` и выполнение `command.Execute()`.

## Функциональность

- Ввод профиля пользователя и команда `profile`
- `help` — вывод списка доступных команд и флагов
- `add "текст"` — добавление однострочной задачи
- `add --multiline` (`-m`) — добавление многострочной задачи (завершение ввода строкой `!end`)
- `view [флаги]` — вывод задач в виде выровненной таблицы (текст обрезается до 30 символов с `...`):
  - без флагов — только текст задачи
  - `--index`, `-i` — индекс задачи
  - `--status`, `-s` — статус задачи
  - `--update-date`, `-d` — дата последнего изменения
  - `--all`, `-a` — все колонки одновременно
  - короткие флаги можно комбинировать (например, `view -is`, `view -i -d`)
- `read <индекс>` — вывод полного текста задачи, статуса и даты последнего изменения
- `done <индекс>` — отметить задачу выполненной
- `update <индекс> "текст"` — обновить текст задачи
- `delete <индекс>` — удалить задачу
- `exit` — выход из программы
