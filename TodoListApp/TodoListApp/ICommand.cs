using System;

// ICommand — интерфейс команды (Лекция 7 «Наследование, интерфейсы»).
// любая команда программы умеет выполниться методом Execute().
interface ICommand
{
    void Execute();
}