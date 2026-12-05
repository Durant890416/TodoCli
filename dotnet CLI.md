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

