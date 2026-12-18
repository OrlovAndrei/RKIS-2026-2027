class UpdateCommand : ICommand
{
    private TodoList Todos { get; }
    public int Index { get; }
    public string Text { get; }

    public UpdateCommand(TodoList todoList, int index, string text)
    {
        Todos = todoList;
        Index = index;
        Text = text;
    }

    public void Execute()
    {
        Todos.GetItem(Index).UpdateText(Text);
        FileManager.SaveTodos(Todos, FileManager.TodoPath);
    }

}
