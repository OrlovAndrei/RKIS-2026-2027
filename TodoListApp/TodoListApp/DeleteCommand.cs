using System;

// DeleteCommand — команда delete (Лекция 7 «Наследование, интерфейсы»).
// Реализует интерфейс ICommand и удаляет задачу из списка по номеру.
// Номер задачи парсер кладёт в свойство Index.
class DeleteCommand : ICommand
{
    // Список задач, с которым работает команда
    public TodoList TodoList { get; }

    // Номер задачи с экрана (1..Count), который указал пользователь.
    // По умолчанию -1: если номер не разобрался, парсер его не трогает.
    public int Index { get; set; } = -1;

    public DeleteCommand(TodoList todoList)
    {
        TodoList = todoList;
    }

    public void Execute()
    {
        if (Index == -1)
        {
            Console.WriteLine("Использование: delete <номер задачи>");
            return;
        }

        // Номер с экрана переводим в индекс массива
        int index = TodoList.GetIndexByNumber(Index);

        if (index == -1)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        // Сначала показываем текст удаляемой задачи, потом удаляем
        TodoItem item = TodoList.GetItem(index);
        Console.WriteLine($"Задача удалена: {item.Text}");

        // Сдвиг массива внутри TodoList.Delete
        TodoList.Delete(index);

        // После изменения списка сохраняем задачи в файл
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
    }
}