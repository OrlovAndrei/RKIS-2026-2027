using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using TodoListApp;

var checks = new List<(string Name, Action Run)>();
var tempRoot = Path.Combine(Path.GetTempPath(), "TodoListApp-checks-" + Guid.NewGuid());
Directory.CreateDirectory(tempRoot);
var normalOutput = Console.Out;

void Check(string name, Action run) => checks.Add((name, run));
void Require(bool condition, string message = "Unexpected result")
{
    if (!condition) throw new InvalidOperationException(message);
}
string Capture(Action run)
{
    var before = Console.Out;
    using var output = new StringWriter();
    try { Console.SetOut(output); run(); return output.ToString(); }
    finally { Console.SetOut(before); }
}
void Reset()
{
    AppInfo.Profiles = new();
    AppInfo.UserTodos = new();
    AppInfo.CurrentProfileId = null;
    AppInfo.UndoStack.Clear();
    AppInfo.RedoStack.Clear();
    AppInfo.DataDirPath = Path.Combine(tempRoot, Guid.NewGuid().ToString());
    Directory.CreateDirectory(AppInfo.DataDirPath);
    AppInfo.ProfileCsvPath = Path.Combine(AppInfo.DataDirPath, "profile.csv");
    var profile = new Profile(Guid.NewGuid(), "alice", "test-password", "Алиса", "Тест", 2005);
    AppInfo.Profiles.Add(profile);
    AppInfo.SwitchProfile(profile.Id);
}
void Execute(string input)
{
    var command = CommandParser.Parse(input);
    command.Execute();
    if (command is UndoableCommand undoable && undoable.IsExecuted)
    {
        AppInfo.UndoStack.Push(command);
        AppInfo.RedoStack.Clear();
    }
}
TodoList Current() => AppInfo.CurrentTodos ?? throw new InvalidOperationException("No profile");
string Cli(string directory, string input)
{
    Directory.CreateDirectory(directory);
    string app = typeof(AppInfo).Assembly.Location;
    string copiedApp = Path.Combine(directory, "TodoListApp.dll");
    File.Copy(app, copiedApp, true);
    string host = string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath), "dotnet", StringComparison.OrdinalIgnoreCase)
        ? Environment.ProcessPath!
        : Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", "..", OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet"));
    var info = new ProcessStartInfo(host)
    {
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        WorkingDirectory = directory
    };
    info.ArgumentList.Add("exec");
    info.ArgumentList.Add("--runtimeconfig");
    info.ArgumentList.Add(Path.ChangeExtension(Assembly.GetExecutingAssembly().Location, ".runtimeconfig.json"));
    info.ArgumentList.Add(copiedApp);
    using var process = Process.Start(info)!;
    var outputTask = process.StandardOutput.ReadToEndAsync();
    var errorTask = process.StandardError.ReadToEndAsync();
    process.StandardInput.Write(input);
    process.StandardInput.Close();
    if (!process.WaitForExit(10000))
    {
        process.Kill(true);
        throw new InvalidOperationException("CLI did not exit within 10 seconds");
    }
    string output = outputTask.GetAwaiter().GetResult();
    string error = errorTask.GetAwaiter().GetResult();
    Require(process.ExitCode == 0, "CLI failed: " + error);
    return output;
}

Check("add, update and automatic CSV save", () => {
    Reset(); Execute("add \"Купить хлеб\""); Execute("update 0 \"Купить молоко\"");
    Require(Current().Count == 1 && Current()[0].Text == "Купить молоко");
    Require(FileManager.LoadTodos(AppInfo.GetUserTodoPath(AppInfo.CurrentProfileId!.Value))[0].Text == "Купить молоко");
});
Check("all defined statuses survive CSV round trip", () => {
    Reset(); foreach (var status in Enum.GetValues<TodoStatus>()) { var item = new TodoItem(status.ToString()); item.SetStatus(status); Current().Add(item); }
    var loaded = FileManager.LoadTodos(AppInfo.GetUserTodoPath(AppInfo.CurrentProfileId!.Value));
    Require(loaded.Select(item => item.Status).SequenceEqual(Enum.GetValues<TodoStatus>()));
});
Check("task CSV preserves semicolons, quotes and multiline text", () => {
    Reset(); string text = "Первая; \"строка\"\nВторая строка"; Current().Add(new TodoItem(text));
    Require(FileManager.LoadTodos(AppInfo.GetUserTodoPath(AppInfo.CurrentProfileId!.Value))[0].Text == text);
});
Check("task CSV preserves literal backslash-n and Windows paths", () => {
    Reset(); string text = @"C:\new\notes; literal \n and \"; Current().Add(new TodoItem(text));
    Require(FileManager.LoadTodos(AppInfo.GetUserTodoPath(AppInfo.CurrentProfileId!.Value))[0].Text == text);
});
Check("profile CSV preserves special characters", () => {
    Reset(); var original = new Profile(Guid.NewGuid(), "login;name", "pass;\"word", "Имя;\"тест\"", @"C:\new\name", 2004);
    FileManager.SaveProfiles(new() { original }, AppInfo.ProfileCsvPath);
    var loaded = FileManager.LoadProfiles(AppInfo.ProfileCsvPath).Single();
    Require(loaded.Id == original.Id && loaded.Login == original.Login && loaded.Password == original.Password && loaded.FirstName == original.FirstName && loaded.LastName == original.LastName && loaded.BirthYear == original.BirthYear);
});
Check("legacy unquoted profile CSV remains readable", () => {
    Reset(); var id = Guid.NewGuid(); File.WriteAllText(AppInfo.ProfileCsvPath, $"Id;Login;Password;FirstName;LastName;BirthYear\n{id};legacy;pass;Иван;Тест;2000\n");
    var loaded = FileManager.LoadProfiles(AppInfo.ProfileCsvPath).Single(); Require(loaded.Id == id && loaded.Login == "legacy" && loaded.BirthYear == 2000);
});
Check("undo and redo preserve task order, text and status", () => {
    Reset(); Execute("add first"); Execute("add second"); Execute("update 0 changed"); Execute("status 0 completed"); Execute("delete 0");
    Require(Current().Count == 1 && Current()[0].Text == "second");
    Execute("undo"); Execute("undo"); Execute("undo"); Require(Current()[0].Text == "first" && Current()[0].Status == TodoStatus.NotStarted);
    Execute("redo"); Execute("redo"); Execute("redo"); Require(Current().Count == 1 && Current()[0].Text == "second");
});
Check("redo of multiline add does not prompt again", () => {
    Reset(); var input = Console.In; try { Console.SetIn(new StringReader("one\ntwo\n!end\n")); Execute("add -m"); } finally { Console.SetIn(input); }
    Execute("undo"); Execute("redo"); Require(Current().Single().Text == "one\ntwo");
});
Check("failed mutations preserve undo and redo history", () => {
    Reset(); Execute("add first"); Execute("undo"); Execute("delete 99"); Execute("update 0 \"\""); Execute("add \"\"");
    Require(AppInfo.UndoStack.Count == 0 && AppInfo.RedoStack.Count == 1); Execute("redo"); Require(Current().Single().Text == "first");
});
Check("new successful mutation clears redo", () => {
    Reset(); Execute("add first"); Execute("undo"); Execute("add second"); Require(AppInfo.RedoStack.Count == 0 && Current().Single().Text == "second");
});
Check("profiles isolate tasks and clear history", () => {
    Reset(); var first = AppInfo.CurrentProfileId!.Value; Execute("add private-first");
    var second = new Profile(Guid.NewGuid(), "bob", "pw", "Боб", "Тест", 2004); AppInfo.Profiles.Add(second); AppInfo.SwitchProfile(second.Id);
    Require(Current().Count == 0 && AppInfo.UndoStack.Count == 0 && AppInfo.RedoStack.Count == 0); Execute("add private-second"); AppInfo.SwitchProfile(first);
    Require(Current().Single().Text == "private-first" && AppInfo.UndoStack.Count == 0);
});
Check("logout clears the current profile", () => { Reset(); Execute("profile --out"); Require(AppInfo.CurrentProfileId == null && AppInfo.CurrentTodos == null); });
Check("unknown and malformed commands do not throw", () => {
    foreach (string input in new[] { "", "unknown", "read x", "delete x", "update x text", "status x invalid", "status 0 invalid" }) Require(CommandParser.Parse(input) is HelpCommand);
});
Check("undefined numeric status is rejected", () => { Require(CommandParser.Parse("status 0 999") is HelpCommand); });
Check("view defaults to text only", () => { var c = (ViewCommand)CommandParser.Parse("view"); Require(!c.ShowIndex && !c.ShowStatus && !c.ShowDate); });
Check("view -d displays the date without changing the filter", () => { var c = (ViewCommand)CommandParser.Parse("view -d"); Require(c.ShowDate && !c.ShowIndex && !c.ShowStatus && c.StatusFilter == null); });
Check("view --all enables every column", () => { var c = (ViewCommand)CommandParser.Parse("view --all"); Require(c.ShowIndex && c.ShowStatus && c.ShowDate); });
Check("view supports combined short flags", () => { var c = (ViewCommand)CommandParser.Parse("view -isd"); Require(c.ShowIndex && c.ShowStatus && c.ShowDate); });
Check("view supports long display flags", () => { var c = (ViewCommand)CommandParser.Parse("view --index --status --update-date"); Require(c.ShowIndex && c.ShowStatus && c.ShowDate); });
Check("view aligns the status and date columns", () => {
    Reset(); Current().Add(new TodoItem("a")); Current().Add(new TodoItem("a longer task"));
    var lines = Capture(() => Current().View(true, true, true)).Split('\n', StringSplitOptions.RemoveEmptyEntries);
    Require(lines.Length == 2 && lines[0].IndexOf("NotStarted", StringComparison.Ordinal) == lines[1].IndexOf("NotStarted", StringComparison.Ordinal));
});
Check("read preserves full task text", () => {
    Reset(); string text = new string('Я', 80) + "\nПродолжение"; Current().Add(new TodoItem(text));
    Require(Capture(() => Execute("read 0")).Contains(text));
});
Check("invalid task indexes are harmless", () => { Reset(); Require(Current().GetItem(-1) == null && !Current().Delete(2) && !Current().Update(0, "x") && !Current().SetStatus(0, TodoStatus.Completed)); });
Check("all mutation events fire and persist", () => {
    Reset(); int added = 0, deleted = 0, updated = 0, status = 0;
    Current().OnTodoAdded += _ => added++; Current().OnTodoDeleted += _ => deleted++; Current().OnTodoUpdated += _ => updated++; Current().OnStatusChanged += _ => status++;
    Execute("add one"); Execute("update 0 two"); Execute("status 0 completed"); Execute("delete 0");
    Require(added == 1 && deleted == 1 && updated == 1 && status == 1 && FileManager.LoadTodos(AppInfo.GetUserTodoPath(AppInfo.CurrentProfileId!.Value)).Count == 0);
});
Check("CLI registration, commands, restart and login", () => {
    string directory = Path.Combine(tempRoot, "cli-main");
    string first = Cli(directory, "n\ncli-user\ntest-password\nИван\nТест\n2005\nadd \"Задача; тест\"\nupdate 0 \"Готовая задача\"\nstatus 0 completed\nundo\nredo\nview -a\nexit\n");
    Require(first.Contains("Профиль успешно создан") && first.Contains("Completed") && first.Contains("Готовая задача"));
    string second = Cli(directory, "y\ncli-user\ntest-password\nview -a\nexit\n");
    Require(second.Contains("Успешный вход") && second.Contains("Готовая задача") && second.Contains("Completed"));
});
Check("CLI rejects incorrect password then accepts correct login", () => {
    string directory = Path.Combine(tempRoot, "cli-main");
    string output = Cli(directory, "y\ncli-user\nwrong\ny\ncli-user\ntest-password\nexit\n");
    Require(output.Contains("неверный логин или пароль") && output.Contains("Успешный вход"));
});
Check("CLI rejects duplicate logins regardless of case", () => {
    string output = Cli(Path.Combine(tempRoot, "cli-main"), "n\nCLI-USER\n"); Require(output.Contains("уже существует"));
});
Check("CLI handles EOF without a profile", () => { Require(Cli(Path.Combine(tempRoot, "cli-eof"), "").Contains("Управление профилями")); });
Check("CLI does not create an incomplete profile at EOF", () => {
    string directory = Path.Combine(tempRoot, "cli-partial"); Cli(directory, "n\nunfinished\n"); Require(FileManager.LoadProfiles(Path.Combine(directory, "data", "profile.csv")).Count == 0);
});
Check("CLI rejects an invalid birth year", () => {
    string directory = Path.Combine(tempRoot, "cli-year"); Cli(directory, "n\nbad-year\npw\nИван\nТест\nnot-a-year\n"); Require(FileManager.LoadProfiles(Path.Combine(directory, "data", "profile.csv")).Count == 0);
});

int failed = 0;
try
{
    foreach (var check in checks)
    {
        try { Capture(check.Run); normalOutput.WriteLine("PASS " + check.Name); }
        catch (Exception exception) { failed++; normalOutput.WriteLine("FAIL " + check.Name + ": " + exception.Message); }
    }
    normalOutput.WriteLine($"Result: {checks.Count - failed}/{checks.Count} checks passed.");
}
finally
{
    string absoluteRoot = Path.GetFullPath(tempRoot);
    string tempParent = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath())) + Path.DirectorySeparatorChar;
    if (!absoluteRoot.StartsWith(tempParent, StringComparison.OrdinalIgnoreCase) ||
        !Path.GetFileName(absoluteRoot).StartsWith("TodoListApp-checks-", StringComparison.Ordinal))
        throw new InvalidOperationException("Refusing to remove a directory outside the check workspace");
    Directory.Delete(absoluteRoot, true);
}
return failed == 0 ? 0 : 1;
