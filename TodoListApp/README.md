# TodoListApp

Запуск из папки проекта — `dotnet run` (.NET 8 SDK), команды — `help`.
Поставьте статус командой `status 0 completed` или `status 0 inprogress`.
Статусы: `NotStarted`, `InProgress`, `Completed`, `Postponed`, `Failed`.
Команда `view --status` показывает их в таблице. Список задач поддерживает индексатор и `foreach`.
CSV хранит имя статуса. Старые строки с `true` и `false` конвертируются при загрузке.
