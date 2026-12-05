using System.Runtime.CompilerServices;

namespace TodoCli;

public class TodoItem
{
    //自動實作屬性(Auto-Implemented Property)
    public int Id { get; private set; }  //get（取值／讀取）： 允許外部讀取 Id 的值。 set（設值／寫入）： 允許外部修改 Id 的值。
    public string Title { get; set; }  //get（取值／讀取）： 允許外部讀取 Title 的值。 set（設值／寫入）： 允許外部修改 Title 的值。
    public bool IsCompleted { get; set; }  //get（取值／讀取）： 允許外部讀取 IsCompleted 的值。 set（設值／寫入）： 允許外部修改 IsCompleted 的值。
    public DateTime CreatedAt { get; set; }  //get（取值／讀取）： 允許外部讀取 CreatedAt 的值。 set（設值／寫入）： 允許外部修改 CreatedAt 的值。

    // 建構式：建立 TodoItem 時自動帶入預設值
    public TodoItem(int id, string title)
    {
        Id = id;
        Title = title;
        IsCompleted = false;
        CreatedAt = DateTime.Now;
    }
    public void MarkAsCompleted()
    {
        IsCompleted = true;
    }
    // 覆寫 ToString()，方便在主控台格式化印出
    public override string ToString()
    {
        string status = IsCompleted ? "[完成]" : "[未完成]";
        return $"#{Id} {status} {Title} (建立時間: {CreatedAt:yyyy-MM-dd HH:mm})";
    }

    
}