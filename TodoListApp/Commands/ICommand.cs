namespace TodoListApp;

public interface ICommand
{
    bool ChangesState => false;
    void Execute();
    void Unexecute() { }
}
