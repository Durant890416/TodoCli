namespace TodoCli;

public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }

    // 建構式：建立 TodoItem 時自動帶入預設值
    public TodoItem(int id, string title)
    {
        Id = id;
        Title = title;
        IsCompleted = false;
        CreatedAt = DateTime.Now;
    }

    // 覆寫 ToString()，方便在主控台格式化印出
    public override string ToString()
    {
        string status = IsCompleted ? "[完成]" : "[未完成]";
        return $"#{Id} {status} {Title} (建立時間: {CreatedAt:yyyy-MM-dd HH:mm})";
    }
}