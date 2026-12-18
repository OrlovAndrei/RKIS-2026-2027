Занятие 10

Добавлен статический класс AppInfo со свойствами Todos, CurrentProfile, UndoStack и RedoStack. Команды переведены на использование AppInfo вместо передачи объектов через параметры.

В интерфейс ICommand добавлен метод Unexecute, реализована отмена действий для команд add, delete, update и status.

Добавлены команды undo и redo, работающие со стеками UndoStack и RedoStack. Обновлена команда help.
