# 擁抱內在批評者

### Embrace Your Inner Critic

一個低干擾、一次一題的引導式自我覺察日記。陪伴使用者辨認內在批評者的聲音，記錄觸發情境、情緒與行為，並自行探索可能的經驗連結。

![Nuxt 4](https://img.shields.io/badge/Nuxt-4-00DC82?logo=nuxt.js&logoColor=white) ![Vue 3](https://img.shields.io/badge/Vue-3-42B883?logo=vuedotjs&logoColor=white) ![TypeScript](https://img.shields.io/badge/TypeScript-5-3178C6?logo=typescript&logoColor=white) ![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10-512BD4?logo=dotnet&logoColor=white) ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Supabase-4169E1?logo=postgresql&logoColor=white)

**開發與測試中** · [產品定義](PRODUCT.md) · [部署說明](DEPLOYMENT.md) · [後端設定](backend/README.md)

![產品首頁](docs/portfolio/media/hero-desktop.png)

> 這不是空白筆記，也不要求使用者立刻找出「正確答案」。每次只看一個問題；不知道、跳過或先停下來，都可以。

<details>
<summary>目錄</summary>

- [產品想解決的問題](#產品想解決的問題)
- [目前可以做什麼](#目前可以做什麼)
- [主要畫面](#主要畫面)
- [產品原則與安全界線](#產品原則與安全界線)
- [技術架構](#技術架構)
- [本機啟動](#本機啟動)
- [測試環境](#測試環境)
- [目前進度與待驗證事項](#目前進度與待驗證事項)
- [專案文件](#專案文件)

</details>

## 產品想解決的問題

一般筆記工具彈性很高，但使用者得自行決定寫什麼、如何分類，以及怎麼從混亂的感受中找出可觀察的線索。情緒升高時，這些額外決定可能讓人更難開始。

「擁抱內在批評者」把反省日記拆成小而明確的步驟，幫助使用者逐步分開「發生了什麼」、「內在批評者說了什麼」，以及情緒和行為如何受到影響。產品提供覺察與紀錄空間，不替使用者下結論。

### 引導式覺察日記

使用者可以先透過短動畫認識並替內在批評者命名，再登入並逐題記錄：

1. 什麼情況觸發了他？
2. 他說了哪一句感受最強烈的話？
3. 情緒受到了什麼影響？
4. 行為受到了什麼影響？
5. 這顆自我批判的種子可能讓我想到哪段較早的經驗？
6. 此刻可以如何轉化這個聲音？

首頁介紹完整五階段方向：識別、檢視、質問、重新定位與和解。
目前可操作的核心日記聚焦識別與檢視。

### 看見我的力量

獨立的 [`/strengths`](frontend/app/pages/strengths.vue) 頁面可記錄具體成功經驗、補充文字與選填特質標籤，支援新增、修改、刪除、依特質篩選，以及回顧各特質的相關紀錄數。

筆數不代表特質強弱。標籤有九個分類、70 個預設詞彙，支援搜尋與自訂；詳見[特質與能力標籤](docs/strength-traits.md)。這項功能與日記及進展追蹤資料分開。

目前介面呈現免費最多 10 筆、一次付費 NT$50 永久解鎖，帳號最多 500 筆。
程式包含 LINE Pay Online API v4 Sandbox 付款請求及確認流程。

## 主要畫面

![內在批評者命名引導](docs/portfolio/media/onboarding.png)

| 引導日記                                                     | 日記回顧                                             | 完成節點                                             |
| ------------------------------------------------------------ | ---------------------------------------------------- | ---------------------------------------------------- |
| ![日記問題與情緒標籤](docs/portfolio/media/journal-step.png) | ![日記回顧](docs/portfolio/media/journal-review.png) | ![點亮地圖節點](docs/portfolio/media/completion.png) |

![手機版首頁](docs/portfolio/media/mobile-flow.png)

以上為實際前端畫面，更多案例與架構素材見[作品集案例](docs/portfolio/CASE_STUDY.zh-TW.md)。

## 產品原則與安全界線

- 原始覺察文字由使用者自己書寫；不提供 AI 代寫、改寫或「正確答案」。
- 探索早期經驗時使用可能性語氣，不判定原因、記憶真偽、他人意圖或核心信念。
- 允許跳過、回答不確定、儲存草稿或停止，不以完成率、連續登入或排行榜催促使用者。
- 產品提供自我覺察與紀錄，不提供疾病診斷、心理治療、醫療建議或危機介入，也不取代合格專業人員。
- 開始書寫前與日記問題頁都有「我現在需要協助」入口，可手動開啟台灣安全協助頁。自動安全文字攔截尚未實作；產品不宣稱能準確評估危機、即時監控或主動報警。
- 若有立即危險，請聯絡台灣緊急服務 `119`／`110`、衛生福利部 [`1925` 安心專線](https://dep.mohw.gov.tw/DOMHAOH/cp-4906-54077-107.html)，或能即時協助的可信任人士。
- 隱私權政策可在登入前及登入後檢視，內容包含資料用途、服務供應商、保存與刪除方式及聯絡管道；登入者可自助刪除帳號與關聯日記、力量紀錄。
- 日記可能包含高度敏感資料。正式公開前仍需完成資料保護設計、安全測試與必要的正式環境驗證。

## 技術架構

| 層級       | 技術                                                                        | 用途                                 |
| ---------- | --------------------------------------------------------------------------- | ------------------------------------ |
| 前端       | Nuxt 4、Vue 3、TypeScript                                                   | 引導流程、日記、力量紀錄與頁面狀態   |
| 樣式與動畫 | Tailwind CSS 4、自訂 CSS、Vue Transition、CSS Animation、Web Animations API | 白綠黑視覺、RWD、角色與節點動畫      |
| 聲音       | HTML Audio、Web Audio API                                                   | 背景音樂與操作音效                   |
| 後端       | ASP.NET Core 10 Web API、ASP.NET Core Identity                              | Google 登入、日記與力量紀錄 API      |
| 身分驗證   | Google OAuth、HttpOnly Cookie                                               | 登入與 Session 管理                  |
| 資料存取   | Entity Framework Core 10                                                    | PostgreSQL 查詢與 migrations         |
| 資料庫     | Supabase PostgreSQL                                                         | 使用者、日記、力量紀錄與付款訂單     |
| 付款原型   | LINE Pay Online API v4 Sandbox                                              | 力量功能一次性解鎖流程；尚非正式金流 |
| 測試       | xUnit、ASP.NET Core integration tests；前端自動化測試待加入                 | 後端 API 與安全回歸                  |

資料流：

```text
Nuxt 網頁 → ASP.NET Core Web API → Entity Framework Core → Supabase PostgreSQL
```

![系統架構圖](docs/portfolio/architecture.svg)

後端負責 Google Cookie 身分驗證、依登入者限制資料存取、輸入與容量限制、分頁、每帳號 500 篇日記與 500 筆力量紀錄上限、rate limit，以及 Cookie 寫入操作的 CSRF 驗證。測試環境預定以單一 Render Web Service 同源提供前端與 API。GitHub Actions 自動建置與測試尚未建立。

### 設計色票

色票定義於 `frontend/app/assets/css/main.css` 的 Tailwind CSS 4 `@theme` 區塊。品牌主色 token 預設為 `--color-brand-ink: #000000`、`--color-brand-surface: #ffffff` 與 `--color-brand-accent: #39ff14`；若更改主色，需一併檢查 `frontend/nuxt.config.ts` 的 `theme-color` 與 `frontend/public/favicon.svg`。

## 本機啟動

需要 Node.js 與 npm。啟動前端開發伺服器：

```bash
cd frontend
npm install
npm run dev
```

使用終端機顯示的本機網址。建立或查看日記需要 Google 登入及可用的 ASP.NET Core API／資料庫；後端、Secret 與資料庫設定見[後端設定](backend/README.md)。

前端可執行的型別檢查與建置：

```bash
npm run typecheck
npm run build
```

## 測試環境

測試環境使用單一 Render Web Service，透過同一 HTTPS 網址提供 Nuxt 前端與 ASP.NET Core API，資料庫使用 Supabase PostgreSQL。Google OAuth、環境變數、Secret、LINE Pay Sandbox 設定與部署後檢查見[測試環境部署說明](DEPLOYMENT.md)。測試站僅供功能驗證，不應存放無法接受外洩的真實日記。

目前程式碼與部署設定存在，不等於目標環境已完成驗證。遠端 migrations、Google OAuth、日記 CRUD 及 Sandbox 付款需依部署文件在目標環境逐項確認。

## 目前進度與待驗證事項

### 已有程式實作

- 一頁式產品首頁、兩段初次使用心理教育動畫、內在批評者命名與名稱修改。
- Google 登入、六題日記、草稿與完成紀錄 CRUD、回顧、五步進展追蹤及總覽。
- 力量紀錄 CRUD、特質搜尋與篩選、紀錄數回顧、免費額度與 LINE Pay Sandbox 解鎖原型。
- 自助刪除帳號與關聯紀錄、隱私權政策、日記流程中的安全協助入口。
- API 登入者資料篩選、Cookie 寫入操作 CSRF 驗證、rate limit、request size、分頁及帳號額度限制。

### 尚待完成或環境驗證

- 確認力量紀錄及購買 migrations 已套用至目標資料庫，並完成 LINE Pay Sandbox 端到端測試。
- 確認測試環境 Google OAuth、日記 CRUD 與資料隔離。
- 完成日記流程 RWD、鍵盤操作與螢幕閱讀器檢查，並加入前端自動化測試。
- 完成正式環境的隱私、安全與部署檢查；正式收費價格、退款條款與上線條件尚未確認。
- 自動安全文字攔截尚未實作。

## 專案文件

- [產品定義與 PRD](PRODUCT.md)
- [頁面流程、動畫分鏡與文案](UX_STORYBOARD.md)
- [看見我的力量功能與資料限制](docs/strengths.md)
- [特質與能力標籤來源](docs/strength-traits.md)
- [測試環境部署](DEPLOYMENT.md)
- [後端本機設定](backend/README.md)
- [作品集案例研究](docs/portfolio/CASE_STUDY.zh-TW.md)
