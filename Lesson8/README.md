Занятие 8

В проект TodoListApp добавлен статический класс FileManager для сохранения и загрузки данных через File, Directory и Path.Combine.

Реализованы методы EnsureDataDirectory, SaveProfile, LoadProfile, SaveTodos и LoadTodos. Профиль сохраняется в profile.txt, список задач сохраняется в todo.csv в формате Index;Text;IsDone;LastUpdate с экранированием кавычек и переносов строк.

При запуске программы проверяется папка data и загружаются сохраненные файлы либо создаются новые. После изменений в списке задач выполняется автоматическое сохранение в todo.csv.
