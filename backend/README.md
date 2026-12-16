# 後端設定

此 API 提供 Google 登入與登入後的日記 CRUD。瀏覽器不會直接連 Supabase；API 使用 ASP.NET Core Identity 驗證使用者，並以使用者 ID 篩選每一筆日記。

不要把連線字串或 Google Client Secret 加入版本控制。先進入 backend/EmbraceInnerCritic.Api，然後以 User Secrets 設定：

    dotnet user-secrets init
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "你的 Supabase PostgreSQL 連線字串"
    dotnet user-secrets set "Authentication:Google:ClientId" "你的 Google OAuth Client ID"
    dotnet user-secrets set "Authentication:Google:ClientSecret" "你的 Google OAuth Client Secret"
    dotnet user-secrets set "NewebPay:MerchantId" "藍新測試商店代號"
    dotnet user-secrets set "NewebPay:HashKey" "藍新測試 HashKey"
    dotnet user-secrets set "NewebPay:HashIv" "藍新測試 HashIV"

在 Google Cloud Console 的 OAuth 用戶端中，加入授權回呼 URI：

    https://localhost:7228/signin-google

藍新本機測試使用 MPG 測試區（金額固定 NT$50）。設定 `NewebPay:MerchantId`、`NewebPay:HashKey`、`NewebPay:HashIv` 與 `NewebPay:UseTestEnvironment=true` 後，登入並從「看見我的力量」頁面測試付款；若尚未取得藍新測試憑證，可使用 Development 模擬購買。藍新須能從外網存取 `NotifyURL`；本機測試可用公開 HTTPS tunnel 並以 `NewebPay:CallbackBaseUrl` 指向該網址。Notify 背景通知驗證成功後才會解鎖。不要將測試或正式憑證寫入設定檔或提交至 Git。

設定完成後，在同一個資料夾建立 migration 與資料表，最後啟動 API：

    dotnet ef migrations add InitialIdentity
    dotnet ef database update
    dotnet run

前端預設在 http://localhost:3000，後端開發 HTTPS 位址為 https://localhost:7228。
