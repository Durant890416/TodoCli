一、dotnet CLI 核心工作流:

&#x09;幾乎所有**建立**、**建置**、**測試**與**管理套件**的動作都能用這幾個指令完成



1.建立方案與專案（從零開始架構）



實務上不會只建單一專案，而是用\*\*方案檔（.sln）\*\*統一管理多個專案：

\# 建立資料夾並進入

mkdir MyCSharpApp \&\& cd MyCSharpApp



\# 建立方案檔

dotnet new sln



\# 建立主控台專案並加入方案

dotnet new console -n AppCore

dotnet sln add AppCore/AppCore.csproj



2.建置、執行與套件管理



\# 編譯並執行指定專案

dotnet run --project AppCore



\# 監聽檔案變更，存檔自動重新編譯執行（開發時超省時間）

dotnet watch --project AppCore



\# 安裝第三方 NuGet 套件（例如 JSON 處理或日誌套件）

dotnet add AppCore package Newtonsoft.Json



=======================================================================

二、Git 搭配 .NET:

&#x09;C# 專案在編譯時會產生大量暫存與輸出檔案，絕對不能把它們推上 Git 倉庫。



1.建立 .gitignore（最關鍵的第一步）

dotnet CLI 內建了官方標準的 .gitignore 範本，會自動排除 bin/、obj/ 以及 IDE 設定檔：



git init

dotnet new gitignore



2.日常開發循環（修改 → 檢查 → 提交），每完成一個小功能或通過編譯，就做一次乾淨的紀錄：



1. 查看目前修改了哪些檔案

git status



2. 將變更加入暫存區

git add .



3. 提交紀錄並寫清楚改了什麼

git commit -m "feat: 修改內容"



4\.	 推送到 GitHub

git push



git config --global user.name "Durant890416"

git config --global user.email "tssh411172@gmail.com"

\-->電腦只需設定一次



git branch -M main

\-->每個專案只需做一次



git remote add origin https://github.com/Durant890416/TodoCli.git

\-->每個專案只需綁定一次(如果重複執行會報錯 error: remote origin already exists）



git push -u origin main

\-->首次推送時加 -u 綁定追蹤一次即可，之後直接打 git push 就好。



=================================================================================

三、開分支實驗新寫法（不怕改壞程式）

想重構或測試 LINQ / 非同步寫法時，先開新分支，改壞了隨時切回 main：



Bash

\# 建立並切換到新分支

git checkout -b feature/linq-practice



\# 確認寫法沒問題後，切回主線並合併

git checkout main

git merge feature/linq-practice

*************2026/12/4練習*************

階段一：模型抽離與基礎清單（物件導向起步）
不要把所有邏輯塞在 Program.cs，先學會用類別（Class）封裝資料與集合操作。

學習重點： class 定義、屬性（{ get; set; }）、建構式、List<T> 集合與 foreach 迴圈。

實作目標： 新增 TodoItem.cs，包含 Id（int）、Title（string）、IsCompleted（bool）與 CreatedAt（DateTime）；在 Program.cs 中建立 List<TodoItem> 並實作主控台互動選單（1. 新增、2. 列出、0. 離開）。

驗證與 Commit： 能連續新增 3 筆待辦並正確印出編號與狀態後，提交 feat: 建立 TodoItem 模型與記憶體新增/列出功能。

*************2026/12/5練習*************

階段二：服務層封裝與查詢篩選（LINQ 與例外處理）
把操作清單的邏輯從 Program.cs 抽離出來，讓主程式只負責顯示與接收輸入。

學習重點： 類別職責分離、LINQ（.Where()、.FirstOrDefault()、.Count()）、可為 Null 參考型別（TodoItem?）與輸入驗證（int.TryParse、try-catch）。

實作目標： 建立 TodoService.cs，實作「標記完成」與「刪除待辦」方法；加入「只看未完成項目」篩選功能，並確保輸入非數字或不存在的 ID 時程式不會崩潰。

驗證與 Commit： 測試輸入錯誤 ID 仍能正常提示後，提交 feat: 抽離 TodoService 並加入完成、刪除與未完成篩選。

階段三：資料持久化（JSON 序列化與檔案讀寫）
讓程式關閉重開後，原本建立的待辦事項依然保留。

學習重點： .NET 內建 System.Text.Json（JsonSerializer.Serialize / Deserialize）、File 檔案操作與路徑處理（Path.Combine）。

實作目標： 在 TodoService 中加入 SaveToFile() 與 LoadFromFile()，每次新增、完成或刪除後自動寫入 todos.json；啟動程式時自動讀取既有檔案（若檔案不存在則回傳空清單）。

驗證與 Commit： 新增資料後關閉終端機，重新 dotnet run 確認資料仍在（記得把測試產生的 todos.json 加入 .gitignore 或保留範例），提交 feat: 整合 System.Text.Json 實現本機檔案持久化。

*************2026/12/6練習*************

階段四：非同步檔案 I/O（async / await）
接觸現代 C# 最核心的非同步程式設計模式，理解 I/O 等待的寫法。

學習重點： Task、Task<T>、async 與 await 關鍵字、File.WriteAllTextAsync 與 File.ReadAllTextAsync。

實作目標： 將 TodoService 內的存檔與讀檔方法改寫為非同步版本（慣例命名為 SaveAsync() 與 LoadAsync()），並在 Program.cs 中使用 await 呼叫。

驗證與 Commit： 確認功能與階段三完全一致且無編譯警告後，提交 refactor: 將檔案讀寫重構為 async/await 非同步操作。

階段五：加入單元測試（工程化收尾）
學會用程式驗證程式，為後續寫 Web API 或大型專案打底。

學習重點： dotnet new xunit 建立測試專案、dotnet sln add、dotnet add reference、Arrange-Act-Assert（3A）測試結構。

實作目標： 在同一個方案下建立 TodoCli.Tests 專案，針對 TodoService 的「新增後數量增加」、「標記不存在的 ID 回傳 false」撰寫單元測試並執行 dotnet test。

驗證與 Commit： 終端機顯示測試全數通過（Passed）後，提交 test: 新增 TodoService 單元測試專案。