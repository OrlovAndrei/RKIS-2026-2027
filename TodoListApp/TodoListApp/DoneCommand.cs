using System;

// DoneCommand — команда done (Лекция 7 «Наследование, интерфейсы»).
// Реализует интерфейс ICommand и отмечает задачу выполненной.
// Номер задачи парсер кладёт в свойство Index.
class DoneCommand : ICommand
{
    // Список задач, с которым работает команда
    public TodoList TodoList { get; }

    // Номер задачи с экрана (1..Count), который указал пользователь.
    // Если номер не разобрался, парсер ставит -1.
    public int Index { get; set; }

    public DoneCommand(TodoList todoList)
    {
        TodoList = todoList;
    }

    public void Execute()
    {
        if (Index == -1)
        {
            Console.WriteLine("Использование: done <номер задачи>");
            return;
        }

        // Номер с экрана переводим в индекс массива
        int index = TodoList.GetIndexByNumber(Index);

        if (index == -1)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        // Задачу получаем из списка через GetItem, меняем только через её метод
        TodoItem item = TodoList.GetItem(index);
        item.MarkDone();

        Console.WriteLine($"Задача отмечена выполненной: {item.GetShortInfo()}");

        // После изменения списка сохраняем задачи в файл
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
    }
}