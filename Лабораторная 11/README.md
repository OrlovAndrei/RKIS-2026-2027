# Лабораторная работа 11 — Struct, Record, профили пользователей

**Автор:** Геворгян Давид  
**Группа:** 3833.9  
**Курс:** РКИС, 2026–2027

## Практическое задание

- Добавлена поддержка нескольких профилей.
- Профиль содержит Id (Guid), Login, Password, FirstName, LastName и BirthYear.
- Профили загружаются из profile.csv и сохраняются в формате Id;Login;Password;FirstName;LastName;BirthYear.
- Для каждого профиля используется отдельный файл todos_<Id>.csv.
- AppInfo хранит список профилей, CurrentProfileId, словарь списков задач и стеки Undo/Redo.
- Команда profile --out или profile -o возвращает к выбору профиля.
- При входе в профиль стеки Undo/Redo очищаются.

## Файлы

- Profile.cs
- AppInfo.cs
- FileManager.cs
- Program.cs

Полный проект для запуска находится в каталоге TodoListApp.
