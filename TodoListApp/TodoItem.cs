using System;

// Одна задача: хранит данные и сама умеет их менять и описывать
public class TodoItem
{
    // Максимальная длина текста задачи в кратком выводе
    private const int MaxShortTextLength = 30;

    private string text;
    private bool isDone;
    private DateTime lastUpdate;

    public TodoItem(string text)
    {
        this.text = text;
        isDone = false;
        lastUpdate = DateTime.Now;
    }

    // Свойства только для чтения: менять данные можно лишь через методы
    public string Text
    {
        get { return text; }
    }

    public bool IsDone
    {
        get { return isDone; }
    }

    public DateTime LastUpdate
    {
        get { return lastUpdate; }
    }

    // Отмечает задачу выполненной и обновляет дату
    public void MarkDone()
    {
        isDone = true;
        lastUpdate = DateTime.Now;
    }

    // Изменяет текст и обновляет дату
    public void UpdateText(string newText)
    {
        text = newText;
        lastUpdate = DateTime.Now;
    }

    // Только текст в одну строку, обрезанный до 30 символов
    public string GetShortText()
    {
        if (string.IsNullOrEmpty(text))
            return "";

        string singleLine = text.Replace("\r\n", " ").Replace("\n", " ");

        if (singleLine.Length > MaxShortTextLength)
            return singleLine.Substring(0, MaxShortTextLength - 3) + "...";

        return singleLine;
    }

    public string GetStatusText()
    {
        return isDone ? "Выполнено" : "Не выполнено";
    }

    public string GetDateText()
    {
        return lastUpdate.ToString("dd.MM.yyyy HH:mm:ss");
    }

    // Краткая информация: текст (до 30 символов), статус, дата
    public string GetShortInfo()
    {
        return $"{GetShortText()} | {GetStatusText()} | {GetDateText()}";
    }

    // Полное описание: полный текст, статус, дата
    public string GetFullInfo()
    {
        return $"{text}\nСтатус: {GetStatusText()}\nДата последнего изменения: {GetDateText()}";
    }
}