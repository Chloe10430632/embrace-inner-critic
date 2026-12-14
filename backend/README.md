# 後端設定

此 API 提供 Google 登入與登入後的日記 CRUD。瀏覽器不會直接連 Supabase；API 使用 ASP.NET Core Identity 驗證使用者，並以使用者 ID 篩選每一筆日記。

不要把連線字串或 Google Client Secret 加入版本控制。先進入 backend/EmbraceInnerCritic.Api，然後以 User Secrets 設定：

    dotnet user-secrets init
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "你的 Supabase PostgreSQL 連線字串"
    dotnet user-secrets set "Authentication:Google:ClientId" "你的 Google OAuth Client ID"
    dotnet user-secrets set "Authentication:Google:ClientSecret" "你的 Google OAuth Client Secret"
    dotnet user-secrets set "Authentication:LinePay:ChannelId" "LINE Pay Sandbox Channel ID"
    dotnet user-secrets set "Authentication:LinePay:ChannelSecret" "LINE Pay Sandbox Channel Secret"

在 Google Cloud Console 的 OAuth 用戶端中，加入授權回呼 URI：

    https://localhost:7228/signin-google

LINE Pay 本機練習使用 Online API v4 Sandbox（後端固定呼叫 Sandbox host，金額固定 NT$50）。開發環境可在「看見我的力量」頁面切換模擬購買狀態；此端點只在 Development 且 `LinePay:EnableSimulation` 為 true 時存在。程式可從 `Authentication:LinePay`（建議）或舊的 `LinePay` 路徑讀取憑證。先套用 `AddStrengthPurchase` migration，再設定 Sandbox 憑證即可實際測試付款。不要將 Sandbox 憑證或正式憑證寫入設定檔或提交至 Git。

設定完成後，在同一個資料夾建立 migration 與資料表，最後啟動 API：

    dotnet ef migrations add InitialIdentity
    dotnet ef database update
    dotnet run

前端預設在 http://localhost:3000，後端開發 HTTPS 位址為 https://localhost:7228。
