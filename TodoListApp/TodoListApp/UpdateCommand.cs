using System;

// UpdateCommand — команда update (Лекция 7 «Наследование, интерфейсы»).
// Реализует интерфейс ICommand и меняет текст существующей задачи.
// Номер задачи и новый текст парсер кладёт в свойства Index и NewText.
class UpdateCommand : ICommand
{
    // Список задач, с которым работает команда
    public TodoList TodoList { get; }

    // Номер задачи с экрана (1..Count), который указал пользователь.
    // По умолчанию -1: если номер не разобрался, парсер его не трогает.
    public int Index { get; set; } = -1;

    // Новый текст задачи. Пустая строка значит, что текста не было.
    public string NewText { get; set; } = "";

    public UpdateCommand(TodoList todoList)
    {
        TodoList = todoList;
    }

    public void Execute()
    {
        if (Index == -1 || NewText == "")
        {
            Console.WriteLine("Использование: update <номер> \"новый текст\"");
            return;
        }

        // Номер с экрана переводим в индекс массива
        int index = TodoList.GetIndexByNumber(Index);

        if (index == -1)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        // Задачу получаем через GetItem и меняем только через её метод
        TodoItem item = TodoList.GetItem(index);
        item.UpdateText(NewText);

        Console.WriteLine($"Задача обновлена: {item.Text}");

        // После изменения списка сохраняем задачи в файл
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
    }
}