# TodoListApp

Консольное приложение для управления списком задач, построенное в объектно-ориентированном стиле с поддержкой нескольких профилей, паттерном «Команда» (Command), отменой/повтором действий (`undo`/`redo`), обобщёнными коллекциями (`List<TodoItem>`, `Dictionary<Guid, List<TodoItem>>`, `Stack<ICommand>`), итераторами (`yield return`) и сохранением данных на диск.

## Структура проекта

- `AppInfo` (`AppInfo.cs`) — статический класс с глобальным состоянием приложения (`Profiles`, `CurrentProfileId`, `TodosByUser`, `Todos`, `CurrentProfile`, `UndoStack`, `RedoStack`, `TodoFilePath`).
- `Profile` (`Profile.cs`) — хранит данные пользователя (`Id`, `Login`, `Password`, `FirstName`, `LastName`, `BirthYear`) и формирует строку профиля через `GetInfo()`.
- `TodoStatus` (`TodoStatus.cs`) — перечисление статусов задачи (`NotStarted`, `InProgress`, `Completed`, `Postponed`, `Failed`).
- `TodoItem` (`TodoItem.cs`) — модель задачи (`Text`, `Status`, `LastUpdate`) с методами `SetStatus()`, `UpdateText()`, `GetShortInfo()`, `GetFullInfo()`.
- `TodoList` (`TodoList.cs`) — управляет списком задач `List<TodoItem>`, поддерживает индексатор `this[int index]`, перебор через `foreach` (`IEnumerable<TodoItem>` и `yield return`), а также события изменения данных (`OnTodoAdded`, `OnTodoDeleted`, `OnTodoUpdated`, `OnStatusChanged`).
- `ICommand` (`ICommand.cs`) — интерфейс команды с методами `Execute()` и `Unexecute()`.
- `Commands/` — реализации команд (`AddCommand`, `ViewCommand`, `ReadCommand`, `StatusCommand`, `DeleteCommand`, `UpdateCommand`, `UndoCommand`, `RedoCommand`, `ProfileCommand`, `HelpCommand`, `ExitCommand`, `InvalidCommand`).
- `CommandParser` (`CommandParser.cs`) — статический класс со словарём делегатов `Dictionary<string, Func<string, ICommand>>` и методом `Parse()` для разбора команд, флагов и аргументов.
- `FileManager` (`FileManager.cs`) — сохранение и загрузка профилей (`data/profile.csv`, `Id;Login;Password;FirstName;LastName;BirthYear`) и задач каждого пользователя (`data/todos_<Id>.csv`, `Index;Text;Status;LastUpdate`); метод `SaveTodoList` подписан на события `TodoList`.
- `Program.cs` — точка входа, вход/регистрация профиля при запуске и главный цикл команд.

## Функциональность

- Поддержка нескольких профилей пользователей: вход по логину и паролю (`y`) или регистрация нового профиля (`n`) при запуске
- Изолированное хранение задач для каждого пользователя (`data/todos_<Id>.csv`) и очистка стеков `undo`/`redo` при смене профиля
- `profile` — показать данные текущего пользователя; `profile --out` (`-o`) — выйти из профиля к выбору пользователя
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
- `undo` — отмена последней изменяющей команды (`add`, `update`, `status`, `delete`)
- `redo` — повтор отменённой команды
- `exit` — выход из программы
