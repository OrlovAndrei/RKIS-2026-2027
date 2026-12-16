# Практическая работа №9

Статусы загружаются через Enum.Parse. Файлы задания 8 с true и false тоже поддерживаются.

## TodoList

Консольная программа на C# и .NET 10. Выполните `dotnet run` в папке TodoListApp. Введите имя, фамилию и год рождения. Нумерация с нуля, после удаления индексы сдвигаются.

```text
help — справка, profile — профиль, exit — выход
add "текст" — добавить задачу
add -m или --multiline — ввод до отдельной строки !end
view — список задач. Флаги можно объединять, например view -is
-i --index — индекс, -s --status — статус, -d --update-date — дата
-a --all — все столбцы
read 0 — полный текст
status 0 completed — изменить статус
Статусы: notstarted, inprogress, completed, postponed, failed
update 0 "текст" — изменить, delete 0 — удалить
```

В таблице видны первые 30 символов. Чтобы прочитать задачу целиком, используйте `read`.

`TodoItem` хранит текст, статус и дату, `TodoList` управляет задачами, `Profile` вычисляет возраст по году рождения.

## Практические работы

В ветке `master` находится итоговая работа №9. Предыдущие версии доступны по ссылкам ниже.

[№1 · Git и GitHub](https://github.com/DIKO-FOX/pervay) · [№2](https://github.com/DIKO-FOX/RKIS-2026-2027/tree/practice-2) · [№3](https://github.com/DIKO-FOX/RKIS-2026-2027/tree/practice-3) · [№4](https://github.com/DIKO-FOX/RKIS-2026-2027/tree/practice-4) · [№5](https://github.com/DIKO-FOX/RKIS-2026-2027/tree/practice-5) · [№6](https://github.com/DIKO-FOX/RKIS-2026-2027/tree/practice-6) · [№7](https://github.com/DIKO-FOX/RKIS-2026-2027/tree/practice-7) · [№8](https://github.com/DIKO-FOX/RKIS-2026-2027/tree/practice-8) · [№9](https://github.com/DIKO-FOX/RKIS-2026-2027/tree/practice-9)

1. Репозиторий Git, ветвление, слияние и отчёт со скриншотами.

2. Ввод данных пользователя и расчёт возраста.
3. Цикл команд и расширяемый массив.
4. Методы, даты и удаление со сдвигом.
5. Флаги, таблица и многострочный ввод.
6. Классы профиля, списка и задачи.
7. Метод `CommandParser.Parse` создаёт команду, цикл вызывает `Execute`.
8. Профиль и задачи автоматически сохраняются в `data/profile.txt` и `data/todo.csv`.
9. Список поддерживает пять статусов. Команда `status` заменяет прежнюю отметку о выполнении.

## Автор
Дмитрий Короткий 2122
