using System;

// ViewCommand — команда view (Лекция 7 «Наследование, интерфейсы»).
// Реализует интерфейс ICommand и показывает таблицу задач.
// Флаги отображения колонок оформлены как свойства bool.
class ViewCommand : ICommand
{
    // Список задач, с которым работает команда
    public TodoList TodoList { get; }

    // Флаги отображения: колонки «№», «Статус», «Дата»
    public bool ShowIndex { get; set; }
    public bool ShowStatus { get; set; }
    public bool ShowDate { get; set; }

    public ViewCommand(TodoList todoList)
    {
        TodoList = todoList;
    }

    public void Execute()
    {
        // Шапка и строки таблицы печатаются классом TodoList
        // (пустой список тоже обрабатывается внутри View)
        TodoList.View(ShowIndex, ShowStatus, ShowDate);
    }
}