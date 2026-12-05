using System;

// ReadCommand — команда read (Лекция 7 «Наследование, интерфейсы»).
// Реализует интерфейс ICommand и показывает задачу целиком, без обрезки.
// Номер задачи парсер кладёт в свойство Index.
class ReadCommand : ICommand
{
    // Список задач, с которым работает команда
    public TodoList TodoList { get; }

    // Номер задачи с экрана (1..Count), который указал пользователь.
    // По умолчанию -1: если номер не разобрался, парсер его не трогает.
    public int Index { get; set; } = -1;

    public ReadCommand(TodoList todoList)
    {
        TodoList = todoList;
    }

    public void Execute()
    {
        if (Index == -1)
        {
            Console.WriteLine("Использование: read <номер задачи>");
            return;
        }

        // Номер с экрана переводим в индекс массива
        int index = TodoList.GetIndexByNumber(Index);

        if (index == -1)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        // Полное описание собирает TodoItem
        Console.WriteLine(TodoList.GetItem(index).GetFullInfo());
    }
}