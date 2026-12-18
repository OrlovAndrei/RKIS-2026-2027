Занятие 12

В классе CommandParser разбор команд переведен на словарь делегатов Dictionary<string, Func<string, ICommand>> вместо набора условий if. Обработчики команд регистрируются в статическом конструкторе, при неизвестной команде выводится сообщение и возвращается HelpCommand.

В классе TodoList добавлены события OnTodoAdded, OnTodoDeleted, OnTodoUpdated и OnStatusChanged. Прямые вызовы FileManager из TodoList удалены.

В классе FileManager добавлен метод SaveTodoList, который подписывается на события TodoList при загрузке профиля, обеспечивая автоматическое сохранение задач в файл.
