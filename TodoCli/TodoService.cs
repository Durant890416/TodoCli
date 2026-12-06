namespace TodoCli;

public class TodoService
{
    // 私有欄位：把清單與流水號藏在類別內部，外部不能直接亂改或清空
    private readonly List<TodoItem> _todos = new();
    private int _nextId = 1;

    // 新增待辦事項，並回傳剛建立的項目
    public TodoItem Add(string title)
    {
        TodoItem item = new(_nextId, title.Trim());
        _todos.Add(item);
        // 新增後，流水號自動加 1，確保每個待辦事項都有唯一的編號
        _nextId++;
        return item;
    }

    // 取得所有待辦事項
    public List<TodoItem> GetAll()
    {
        return _todos;
    }

    // 使用 LINQ 篩選出尚未完成的待辦事項
    public List<TodoItem> GetPending()
    {
        return _todos.Where(t => !t.IsCompleted).ToList();
    }

    public List<TodoItem> GetCompleted()
    {
        return _todos.Where(t => t.IsCompleted).ToList();
    }

    public bool MarkAsCompleted(int id)
    {
        TodoItem? item = _todos.FirstOrDefault(t => t.Id == id);
        if (item == null)
        {
            return false;
        }

        item.MarkAsCompleted();
        return true;
    }

    public bool Delete(int id)
    {
        TodoItem? item = _todos.FirstOrDefault(t => t.Id == id);
        if (item == null)
        {
            return false;
        }

        _todos.Remove(item);
        return true;
    }
}