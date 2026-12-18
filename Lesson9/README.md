Занятие 9

В классе TodoList хранение задач переведено с массива на приватный список List<TodoItem>, метод IncreaseArray удален.

Добавлен индексатор для доступа к задачам по индексу и итератор через yield return для перебора задач циклом foreach.

Добавлено перечисление TodoStatus со значениями NotStarted, InProgress, Completed, Postponed и Failed. Поле IsDone заменено на Status, вместо команды done добавлена команда StatusCommand, обновлены CommandParser, HelpCommand и FileManager.
