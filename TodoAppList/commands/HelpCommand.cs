using System;

namespace TodoAppList.commands;

public class HelpCommand: ICommand
{
    public void Execute()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("add \"Текст задачи\" - добавить новую задачу (-m,--multiline) -- многострочный ввод");
        Console.WriteLine("delete Номер задачи - удалить задачу");
        Console.WriteLine("status Номер задачи Статус - изменить статус задачи");
        Console.WriteLine("Статусы - NotStarted/InProgress/Completed/Postponed/Failed");
        Console.WriteLine("update Номер задачи \"Новый текст\" - обновить текст задачи");
        Console.WriteLine("read Номер задачи - получить полный текст задачи");
        Console.WriteLine("view - посмотреть текущие задачи (-i,--index)--выводить номера задач,(-s,--status)--выводить статус задач");
        Console.WriteLine("(-u,--update-date)--выводить дату посл. изменения,(-a,--all)--выводить всю доп. информацию");
        Console.WriteLine("profile - получить данные пользователя");
        Console.WriteLine("help - помощь");
        Console.WriteLine("exit - выход");
    }
}
