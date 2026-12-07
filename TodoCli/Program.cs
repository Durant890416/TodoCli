using TodoCli;

// 改由 TodoService 管理待辦清單與編號，Program.cs 專注於互動與顯示
TodoService todoService = new();
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n=== TodoCli 待辦清單 ===");
    Console.WriteLine("1. 新增待辦事項");
    Console.WriteLine("2. 列出所有待辦事項");
    Console.WriteLine("3. 只看未完成項目");
    Console.WriteLine("4. 只看已完成項目");
    Console.WriteLine("5. 標記待辦事項為完成");
    Console.WriteLine("6. 刪除待辦事項");
    Console.WriteLine("7. 搜尋待辦事項");
    Console.WriteLine("0. 離開");
    Console.Write("請選擇功能: ");

    // 加上 ? 是因為 Console.ReadLine() 可能會回傳 null
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("請輸入待辦內容: ");
            string? inputTitle = Console.ReadLine();

            // 驗證格式
            if (string.IsNullOrWhiteSpace(inputTitle))
            {
                Console.WriteLine("標題不能為空白，已取消新增。");
                break;
            }

            // 新增待辦事項
            TodoItem createdItem = todoService.Add(inputTitle);
            Console.WriteLine($"已新增待辦事項：#{createdItem.Id} {createdItem.Title}");
            break;

        case "2":
            PrintTodos("目前所有待辦清單", todoService.GetAll());
            break;

        case "3":
            PrintTodos("尚未完成的待辦清單", todoService.GetPending());
            break;

        case "4":
            PrintTodos("已完成的待辦清單", todoService.GetCompleted());
            break;

        case "5":
            Console.Write("請輸入要標記為完成的待辦事項編號: ");
            string? inputIdToMark = Console.ReadLine();

            // 防呆：TryParse 會嘗試將字串轉換為整數，成功則存入 idToMark 並回傳 true
            if (!int.TryParse(inputIdToMark, out int idToMark))
            {
                Console.WriteLine("無效的編號，請輸入數字。");
                break;
            }

            if (!todoService.MarkAsCompleted(idToMark))
            {
                Console.WriteLine($"找不到編號為 {idToMark} 的待辦事項。");
                break;
            }

            Console.WriteLine($"已將編號 {idToMark} 的待辦事項標記為完成。");
            break;

        case "6":
            Console.Write("請輸入要刪除的待辦事項編號: ");
            string? inputIdToDelete = Console.ReadLine();

            if (!int.TryParse(inputIdToDelete, out int idToDelete))
            {
                Console.WriteLine("無效的編號，請輸入數字。");
                break;
            }

            if (!todoService.Delete(idToDelete))
            {
                Console.WriteLine($"找不到編號為 {idToDelete} 的待辦事項。");
                break;
            }

            Console.WriteLine($"已刪除編號 {idToDelete} 的待辦事項。");
            break;

        case "7":
            Console.Write("請輸入要搜尋的關鍵字: ");
            string? keyword = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("關鍵字不能為空白，已取消搜尋。");
                break;
            }

            List<TodoItem> searchResults = todoService.Search(keyword);
            PrintTodos($"搜尋結果：包含 \"{keyword}\" 的待辦事項", searchResults);
            break;
            
        case "0":
            isRunning = false;
            Console.WriteLine("程式已結束，再見！");
            break;

        default:
            Console.WriteLine("無效的選項，請輸入 1、2、3、4、5、6 或 0。");
            break;
    }
}
//列出全部待辦、未完成項目
static void PrintTodos(string title, List<TodoItem> todos)
{
    Console.WriteLine($"\n--- {title} ---");
    if (todos.Count == 0)
    {
        Console.WriteLine("目前沒有任何待辦事項。");
        return;
    }

    foreach (TodoItem todo in todos)
    {
        Console.WriteLine(todo);
    }
}