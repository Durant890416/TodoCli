using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace TodoCli;

public class TodoService
{
    // TodoService 類別內部宣告私有欄位：把清單與流水號藏在類別內部，外部不能直接亂改或清空
    private readonly List<TodoItem> _todos = new();
    // 在 private 欄位前面加 _ 方便辨識是內部欄位 (_todos)
    // readonly 只能在建構式中初始化，之後就不能再被修改，確保 _todos 這個清單不會被整個換掉。
    // 實例化一個空的 List<TodoItem> 物件，給 _todos 保管
    private readonly string _filePath;
    private int _nextId = 1;

    // 讓 JSON 檔案加上縮排與換行，方便打開查看
    // 共用的 JsonSerializerOptions，避免每次序列化都要重複建立
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true, //屬性賦值，後面還有一項，用逗號隔開
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    }; //物件初始設定結束，用分號結束整個宣告

    public TodoService(string filePath = "todos.json")
    {
        _filePath = filePath;
        // 啟動服務時先嘗試載入既有存檔，還原待辦清單與下一個流水號
        Load();
    }

    // 新增待辦事項，並回傳剛建立的項目
    public TodoItem Add(string title)
    {
        TodoItem item = new(_nextId, title.Trim());
        _todos.Add(item);
        // 新增後，流水號自動加 1，確保每個待辦事項都有唯一的編號
        _nextId++;
        // 每次變更後立即存檔，避免關閉程式時資料遺失
        Save();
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
        Save();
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
        Save();
        return true;
    }

    // 將目前待辦清單序列化為 JSON 並寫入檔案
    private void Save()
    {
        string json = JsonSerializer.Serialize(_todos, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }

    // 從 JSON 檔案讀取並反序列化還原待辦清單
    private void Load()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return;
        }

        List<TodoItem>? loadedTodos = JsonSerializer.Deserialize<List<TodoItem>>(json, _jsonOptions);
        if (loadedTodos == null || loadedTodos.Count == 0)
        {
            return;
        }

        _todos.Clear();
        _todos.AddRange(loadedTodos);

        // 依現有最大編號往後推算 _nextId，避免重開後新增項目時撞號
        int maxId = _todos.Max(t => t.Id);
        _nextId = maxId + 1;
    }
    // 依關鍵字搜尋待辦事項（忽略大小寫）
    public List<TodoItem> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return new List<TodoItem>();
        }

        string trimmedKeyword = keyword.Trim();

        return _todos
            .Where(t => t.Title.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}