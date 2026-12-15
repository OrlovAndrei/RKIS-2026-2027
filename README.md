# TodoListApp (РКИС — Занятия 1–12)

## Выполнили
Лукьяненко Даниил, Мироненко Данил, группа 3831.9

## Структура репозитория
- `TodoListApp/` — консольное приложение списка задач на C# (.NET 8.0)
- `TodoListApp.sln` — файл решения Visual Studio / .NET
- `TodoListApp.Checks/` — автоматические проверки приложения без дополнительных NuGet-пакетов
- `report.pdf` — отчёт по Занятию 1 (Система контроля версий Git)
- `.gitignore` — исключение артефактов сборки (`bin/`, `obj/`, `.vs/`, `*.user`) и локальной папки `Лекции/`

## Возможности приложения
1. **Многопользовательские профили (`Profile`, `AppInfo`)**:
   - При запуске предлагается войти в существующий профиль (`[y/n]`) или зарегистрировать новый (`Login`, `Password`, `FirstName`, `LastName`, `BirthYear`, `Id` типа `Guid`).
   - Просмотр текущего профиля (`profile`) и выход из профиля для смены пользователя (`profile -o` / `profile --out`).
   - При смене профиля стеки отмены и повтора (`UndoStack`, `RedoStack`) очищаются.
2. **Управление задачами (`TodoList`, `TodoItem`, `TodoStatus`)**:
   - Поддерживаются статусы `TodoStatus`: `NotStarted`, `InProgress`, `Completed`, `Postponed`, `Failed`.
   - `TodoList` использует `List<TodoItem>`, индексатор `this[int index]` и итератор `GetEnumerator()` с `yield return`.
3. **Команды (`ICommand`, `UndoableCommand`, `CommandParser`)**:
   - Разбор команд построен на словаре делегатов `Dictionary<string, Func<string, ICommand>>`.
   - `help` — вывод списка доступных команд.
   - `profile` / `profile -o` (`--out`) — просмотр профиля или выход из него.
   - `add "текст"` — добавление задачи; `add -m` (`--multiline`) — многострочный ввод до строки `!end`.
   - `view` — вывод только текста задач, без дополнительных колонок.
   - `view [флаги]` — выровненные колонки: `--index`/`-i` — индекс, `--status`/`-s` — статус, `--update-date`/`-d` — дата, `--all`/`-a` — все колонки. Короткие флаги можно объединять: `view -isd`. Для даты также поддерживаются `--date` и `-t`.
   - Дополнительные фильтры: `view --done` — выполненные, `view --undone`/`-u` — ещё не начатые задачи.
   - `read <idx>` — подробный просмотр задачи (статус, дата изменения, полный текст).
   - `status <idx> <status>` — изменение статуса задачи.
   - `update <idx> "новый текст"` — изменение текста задачи.
   - `delete <idx>` — удаление задачи по индексу.
   - `undo` / `redo` — отмена и повтор команд изменения задач.
   - `exit` — выход из программы.
4. **События и файловое хранилище (`FileManager`)**:
   - `TodoList` генерирует события `OnTodoAdded`, `OnTodoDeleted`, `OnTodoUpdated`, `OnStatusChanged`.
   - `FileManager.SaveTodoList` подписывается на события в `AppInfo.SwitchProfile`, автоматически сохраняя задачи в CSV без прямой зависимости `TodoList` от файловой системы.
   - Данные хранятся в каталоге `data` рядом со сборкой:
     - `profile.csv` (`Id;Login;Password;FirstName;LastName;BirthYear`)
     - `todos_<Id>.csv` (`Index;Text;Status;LastUpdate`). Текстовые поля экранируются: сохраняются точки с запятой, кавычки, обратные слеши и переносы строк.

## Запуск
Требуются .NET SDK 8 или новее и среда выполнения .NET 8.

```bash
dotnet build TodoListApp.sln
dotnet run --project TodoListApp
```

## Автоматическая проверка
```bash
dotnet run --project TodoListApp.Checks --configuration Release
```

Проверки запускают приложение в отдельных временных каталогах, не затрагивая пользовательские данные. Они проверяют команды, undo/redo, профили, события автосохранения, CSV, флаги вывода, некорректный ввод и повторный вход после перезапуска. Успешный результат — `29/29 checks passed`; код завершения `0`. При ошибке код завершения равен `1`.
