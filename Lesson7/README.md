Занятие 7

В проект TodoListApp добавлен паттерн Команда.

Создан интерфейс ICommand с методом Execute и отдельные классы команд AddCommand, ViewCommand, DoneCommand, DeleteCommand, UpdateCommand, ReadCommand, ProfileCommand, HelpCommand и ExitCommand.

Создан статический класс CommandParser с методом Parse, который разбирает строку ввода и возвращает объект ICommand. Главный цикл в Main вызывает CommandParser.Parse и Execute у полученной команды.
