# TodoListApp

Консольное приложение для управления списком задач, построенное в объектно-ориентированном стиле с использованием паттерна «Команда» (Command), обобщённых коллекций (`List<TodoItem>`), итераторов (`yield return`) и сохранения данных на диск.

## Структура проекта

- `Profile` (`Profile.cs`) — хранит данные пользователя (`FirstName`, `LastName`, `BirthYear`) и формирует строку профиля через `GetInfo()`.
- `TodoStatus` (`TodoStatus.cs`) — перечисление статусов задачи (`NotStarted`, `InProgress`, `Completed`, `Postponed`, `Failed`).
- `TodoItem` (`TodoItem.cs`) — модель задачи (`Text`, `Status`, `LastUpdate`) с методами `SetStatus()`, `UpdateText()`, `GetShortInfo()`, `GetFullInfo()`.
- `TodoList` (`TodoList.cs`) — управляет списком задач `List<TodoItem>`, поддерживает индексатор `this[int index]` и перебор через `foreach` (`IEnumerable<TodoItem>` и `yield return`).
- `ICommand` (`ICommand.cs`) — интерфейс команды с методом `Execute()`.
- `Commands/` — реализации команд (`AddCommand`, `ViewCommand`, `ReadCommand`, `StatusCommand`, `DeleteCommand`, `UpdateCommand`, `ProfileCommand`, `HelpCommand`, `ExitCommand`, `InvalidCommand`).
- `CommandParser` (`CommandParser.cs`) — статический класс с методом `Parse()` для разбора команд, флагов и аргументов.
- `FileManager` (`FileManager.cs`) — сохранение и загрузка профиля (`data/profile.txt`) и задач в CSV-формате (`data/todo.csv`, `Index;Text;Status;LastUpdate`).
- `Program.cs` — точка входа, загрузка/создание файлов данных при запуске и главный цикл команд.

## Функциональность

- Автоматическое сохранение и загрузка профиля (`data/profile.txt`) и задач (`data/todo.csv`) между запусками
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
- `status <индекс> <статус>` — изменение статуса задачи (`NotStarted`, `InProgress`, `Completed`, `Postponed`, `Failed`)
- `update <индекс> "текст"` — обновить текст задачи
- `delete <индекс>` — удалить задачу
- `exit` — выход из программы
