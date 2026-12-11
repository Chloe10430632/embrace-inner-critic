<script setup lang="ts">
useHead({ title: '隱私權政策｜擁抱內在批評者' })

const updatedAt = '2026 年 12 月 11 日'
</script>

<template>
  <section class="scene privacy-scene">
    <article class="privacy-policy">
      <header class="privacy-header">
        <p class="privacy-kicker">擁抱內在批評者</p>
        <h1>隱私權政策</h1>
        <p class="privacy-updated">更新日期：{{ updatedAt }}</p>
      </header>

      <p class="privacy-intro">我們重視你寫下的內容，也希望讓你清楚知道資料如何被使用。本政策說明「擁抱內在批評者」如何蒐集、使用、保存及刪除資料。本網站提供自我覺察與紀錄功能，不提供心理診斷、治療或醫療服務。</p>

      <section>
        <h2>我們蒐集哪些資料</h2>
        <ul>
          <li><strong>Google 帳戶資料：</strong>帳戶識別碼、電子郵件、顯示名稱及頭像網址，用於登入及顯示帳戶資訊。</li>
          <li><strong>你提供的紀錄：</strong>內在批評者名稱、日記回答，以及力量紀錄中的事件、文字與標籤。</li>
          <li><strong>必要技術資料：</strong>登入 Cookie，以及維護網站安全和排除故障所需的技術資訊。</li>
        </ul>
      </section>

      <section>
        <h2>資料如何使用與提供</h2>
        <p>我們使用資料提供登入、保存紀錄及個人回顧功能，並維護網站安全、排除故障。Google、Render 和 Supabase 分別提供登入、網站託管及資料庫服務，可能依其服務需要處理相關資料。</p>
        <p>日記不會公開給其他使用者，也不會用於廣告或 AI 訓練；我們不出售你的個人資料，也不會以 AI 代寫或改寫你的原始文字。</p>
      </section>

      <section>
        <h2>資料儲存與安全</h2>
        <p>主要資料庫目前位於印度孟買；網站服務的實際部署地區依 Render 設定而定。網站使用 HTTPS、登入驗證及伺服器端帳戶權限檢查。Supabase 說明其資料庫採靜態加密，服務供應商也會依各自政策採取安全措施。</p>
        <p>網路服務無法保證絕對沒有風險；我們會依服務運作需要採取合理的資料保護措施。</p>
      </section>

      <section>
        <h2>保存期間與刪除</h2>
        <p>帳戶及紀錄會保存至你自行刪除。你可以刪除個別紀錄，也可以在登入後的右上角選單選擇「刪除帳號與所有資料」。確認後，帳戶、Google 登入關聯、日記及力量紀錄會從主要資料庫刪除，且無法復原。</p>
        <p>服務供應商因安全、維運或備份保留的資料副本，可能依其保留政策於一定期間後清除，未必會與主要資料庫同步立即刪除。</p>
      </section>

      <section>
        <h2>你的選擇與權利</h2>
        <p>你可以依法請求查詢、閱覽或複製個人資料，要求補充或更正、停止蒐集處理利用，或刪除資料。刪除帳號可直接在網站操作；其他個人資料請求請使用本頁底部的聯絡方式。</p>
        <p>Google 登入是保存及讀取個人紀錄的必要條件。日記內容由你自行決定是否輸入，每一題都可以跳過。</p>
      </section>

      <section>
        <h2>敏感內容與服務界線</h2>
        <p>紀錄可能包含健康、心理狀況或其他私密內容，請自行斟酌輸入，並避免記錄可識別他人的不必要資料。本網站不是病歷、診療或危機求助服務。</p>
      </section>

      <section>
        <h2>政策更新</h2>
        <p>若資料處理方式有重大變更，我們會更新本頁及更新日期。</p>
      </section>

      <footer class="privacy-contact">
        <span>資料負責人與聯絡方式</span>
        <span>Chloe Shi · <a href="mailto:chloeysshi.work@gmail.com">chloeysshi.work@gmail.com</a></span>
      </footer>
    </article>
  </section>
</template>
