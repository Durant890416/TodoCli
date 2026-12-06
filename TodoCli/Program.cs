using TodoCli;

List<TodoItem> todos = new(); //<TodoItem>型別參數-->代表這份清單裡每個元素都必須是 TodoItem 型別
int nextId = 1;
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n=== TodoCli 待辦清單 ===");
    Console.WriteLine("1. 新增待辦事項");
    Console.WriteLine("2. 列出所有待辦事項");
    Console.WriteLine("3. 標記待辦事項為完成");
    Console.WriteLine("0. 離開");
    Console.Write("請選擇功能: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("請輸入待辦內容: ");
            //加上?是因為Console.ReadLine()可能會回傳null
            string? inputTitle = Console.ReadLine();

            //驗證格式
            if (string.IsNullOrWhiteSpace(inputTitle))
            {
                Console.WriteLine("標題不能為空白，已取消新增。");
                break;
            }

            //新增待辦事項
            TodoItem item = new(nextId, inputTitle.Trim());
            todos.Add(item);
            nextId++;
            Console.WriteLine("已新增待辦事項！");
            break;

        case "2":
            Console.WriteLine("\n--- 目前待辦清單 ---");
            if (todos.Count == 0)
            {
                Console.WriteLine("目前沒有任何待辦事項。");
                break;
            }

            foreach (TodoItem todo in todos)
            {
                Console.WriteLine(todo);
            }
            break;
        case "3":
            Console.Write("請輸入要標記為完成的待辦事項編號: ");
            string? inputId = Console.ReadLine();

            //防呆
            //TryParse 方法會嘗試將字串(inputId)轉換為整數，如果成功，會將結果存入 idToMark 變數，並返回 true
            if (!int.TryParse(inputId, out int idToMark))
            {
                Console.WriteLine("無效的編號，請輸入數字。");
                break;
            }

            //尋找待辦事項
            //=>代表 使得/滿足
            //t是暫時代稱 也可以寫成 item
            //t => t.Id == idToMark(Lambda 運算式：搜尋條件）
            //整行意思是：在 todos 清單中尋找第一個符合條件的 TodoItem，條件是其 Id 屬性等於 idToMark。
            TodoItem? itemToMark = todos.Find(t => t.Id == idToMark);
            if (itemToMark == null)
            {
                Console.WriteLine($"找不到編號為 {idToMark} 的待辦事項。");
                break;
            }
            //todos中的那筆資料會同步變成已完成
            itemToMark.MarkAsCompleted();
            Console.WriteLine($"已將編號 {idToMark} 的待辦事項標記為完成。");
            break;
        case "0":
            isRunning = false;
            Console.WriteLine("程式已結束，再見！");
            break;

        default:
            Console.WriteLine("無效的選項，請輸入 1、2 或 0。");
            break;
    }
}