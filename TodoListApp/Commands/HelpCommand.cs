namespace TodoListApp;

public sealed class HelpCommand : ICommand
{
    public void Execute() => Console.WriteLine(
        """
        help                                показать команды
        profile                             показать профиль
        profile --out|-o                    выйти из текущего профиля
        add "текст"                         добавить задачу
        add --multiline|-m                  ввести несколько строк, завершить строкой !end
        view [-i] [-s] [-d] [-a]             показать список задач
            --index, --status, --update-date, --all
        read <индекс>                       прочитать задачу
        update <индекс> "новый текст"       изменить текст задачи
        delete <индекс>                     удалить задачу
        status <индекс> <статус>            изменить статус задачи
            NotStarted, InProgress, Completed, Postponed, Failed
        undo                                отменить последнее изменение
        redo                                повторить отменённое изменение
        exit                                выйти из программы
        """);
}
