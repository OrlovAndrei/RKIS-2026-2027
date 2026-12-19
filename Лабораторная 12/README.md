# Лабораторная работа 12 — Делегаты и события

**Автор:** Геворгян Давид  
**Группа:** 3833.9  
**Курс:** РКИС, 2026–2027

## Часть 1. Делегаты команд

В CommandParser используется словарь Dictionary<string, Func<string, ICommand>>. Обработчики команд регистрируются в Init(), а Parse выделяет имя команды и аргументы, находит обработчик и возвращает ICommand.

## Часть 2. События списка задач

TodoList объявляет события OnTodoAdded, OnTodoDeleted, OnTodoUpdated и OnStatusChanged типа Action<TodoItem>. События вызываются после соответствующих изменений. FileManager подписывается на события и сохраняет файл задач текущего профиля. В TodoList нет прямых вызовов FileManager.

## Файлы

- CommandParser.cs
- Commands.cs
- TodoList.cs
- FileManager.cs

Полный проект для запуска находится в каталоге TodoListApp.
