using System;

namespace TodoListApp
{
    internal interface ICommand
    {
        void Execute();
    }
}