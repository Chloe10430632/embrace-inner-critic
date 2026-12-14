<script setup lang="ts">
const navigationOpen = ref(false)
const openingJournalList = ref(false)
const soundPanel = ref(false)
const soundTipVisible = ref(false)
const deleteAccountConfirmOpen = ref(false)
let soundTipTimer: number | undefined
const editingName = ref(false)
const nameDraft = ref('')
const nameError = ref('')
const savingName = ref(false)
const deletingAccount = ref(false)
const accountDeleteError = ref('')
const soundWrap = ref<HTMLElement | null>(null)
const navigationWrap = ref<HTMLElement | null>(null)
const route = useRoute()
const auth = useAuthStore()
const journal = useJournalStore()
const onboarding = useOnboardingStore()
const { user: authUser } = storeToRefs(auth)
const { completed } = storeToRefs(journal)
const { confirmedName } = storeToRefs(onboarding)
const { soundOn, effectsOn, startAmbient, setSound, dispose } = useAudio()

function unlockAudio() {
  if (soundOn.value) startAmbient()
}

function closeMenusOutside(event: PointerEvent) {
  const target = event.target
  if (!(target instanceof Node)) return
  if (!soundWrap.value?.contains(target)) soundPanel.value = false
  if (!navigationWrap.value?.contains(target)) navigationOpen.value = false
}

function startEditingName() {
  nameDraft.value = confirmedName.value
  nameError.value = ''
  editingName.value = true
}

async function saveName() {
  if (savingName.value) return
  if (!authUser.value) {
    nameError.value = '請先登入，才能儲存名稱。'
    return
  }
  savingName.value = true
  try {
    if (!await onboarding.setName(nameDraft.value)) {
      nameError.value = '請輸入 1 至 64 個字的名稱。'
      return
    }
    editingName.value = false
    navigationOpen.value = false
  } catch {
    nameError.value = '名稱目前無法儲存，請稍後再試。'
  } finally {
    savingName.value = false
  }
}

async function handleLogout() {
  navigationOpen.value = false
  await auth.logout()
}

async function handleDeleteAccount() {
  if (deletingAccount.value) return
  deletingAccount.value = true
  accountDeleteError.value = ''
  try {
    await auth.deleteAccount()
    deleteAccountConfirmOpen.value = false
  } catch {
    accountDeleteError.value = '目前無法刪除帳號，請稍後再試。'
    deletingAccount.value = false
  }
}

async function openJournalList() {
  if (openingJournalList.value) return
  openingJournalList.value = true
  navigationOpen.value = false
  try {
    const editing = (journal.stage >= 7 && journal.stage <= 13) || (journal.stage >= 17 && journal.stage <= 21) || journal.stage === 23
    if (route.path === '/journals' && editing && journal.hasContent()) {
      if (!await journal.save(journal.completed, 6)) return
    }
    journal.stage = auth.user ? 6 : 16
    await navigateTo('/journals')
  } finally {
    openingJournalList.value = false
  }
}

onMounted(async () => {
  onboarding.initialize()
  soundTipTimer = window.setTimeout(() => {
    if (!soundOn.value) soundTipVisible.value = true
  }, 3000)
  window.addEventListener('pointerdown', unlockAudio, { once: true })
  window.addEventListener('pointerdown', closeMenusOutside)
  window.addEventListener('keydown', unlockAudio, { once: true })
  setSound(soundOn.value)
  await auth.checkSession()
})
onBeforeUnmount(() => {
  if (soundTipTimer !== undefined) window.clearTimeout(soundTipTimer)
  window.removeEventListener('pointerdown', unlockAudio)
  window.removeEventListener('pointerdown', closeMenusOutside)
  window.removeEventListener('keydown', unlockAudio)
  dispose()
})
watch(soundOn, (enabled) => {
  setSound(enabled)
  if (enabled) soundTipVisible.value = false
})
watch(authUser, (user) => {
  if (!user) editingName.value = false
})
</script>

<template>
  <main class="app-shell" :class="{ 'is-complete': completed }">
    <div class="mist mist-one" />
    <div class="mist mist-two" />

    <header class="topbar">
      <NuxtLink class="brand" to="/" aria-label="回到擁抱內在批評者首頁" @click="navigationOpen = false">
        <img class="brand-mark" src="/favicon.svg" alt="" width="40" height="40">
        <span class="brand-wordmark">
          <span class="tracking-widest">擁抱內在批評者</span>
          <small>EMBRACE YOUR INNER CRITIC</small>
        </span>
      </NuxtLink>
      <div class="topbar-actions">
        <div ref="soundWrap" class="sound-wrap">
          <button class="icon-button" aria-label="聲音設定" @click="soundPanel = !soundPanel; soundTipVisible = false">
            {{ soundOn ? '♪' : '♩' }}
          </button>
          <div v-if="soundTipVisible" class="sound-tip" role="status">
            <button class="sound-tip-close" type="button" aria-label="關閉提示" @click="soundTipVisible = false">×</button>
            <span>點這裡可以開啟背景音樂</span>
            <button class="sound-tip-action" type="button" @click="setSound(true); soundTipVisible = false">開啟音樂</button>
          </div>
          <div v-if="soundPanel" class="sound-panel">
            <label><input v-model="soundOn" type="checkbox"> 背景聲景</label>
            <label><input v-model="effectsOn" type="checkbox"> 按鈕音效</label>
          </div>
        </div>
        <div ref="navigationWrap" class="navigation-wrap">
          <button class="icon-button menu-button" :aria-expanded="navigationOpen" aria-controls="main-navigation" :aria-label="authUser ? '開啟帳戶選單' : '開啟主要導覽'" @click="navigationOpen = !navigationOpen">
            <img v-if="authUser?.pictureUrl" class="menu-avatar" :src="authUser.pictureUrl" alt="" referrerpolicy="no-referrer">
            <template v-else><span /><span /><span /></template>
          </button>
          <nav v-if="navigationOpen" id="main-navigation" class="main-nav" :class="{ 'main-nav-editing': authUser && editingName }" aria-label="主要導覽">
            <p v-if="authUser" class="account-greeting">Hi, {{ authUser.displayName || authUser.email }}</p>
            <button v-if="!authUser" type="button" @click="navigationOpen = false; auth.startGoogleLogin()"><svg class="nav-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M10 17l5-5-5-5M15 12H3" /><path d="M12 3h6a3 3 0 0 1 3 3v12a3 3 0 0 1-3 3h-6" /></svg><span>登入</span></button>
            <NuxtLink to="/" :aria-current="route.path === '/' ? 'page' : undefined" @click="navigationOpen = false"><svg class="nav-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m3 10 9-7 9 7v10H3zM9 20v-7h6v7" /></svg><span>首頁</span></NuxtLink>
            <NuxtLink to="/introduction" :aria-current="route.path === '/introduction' ? 'page' : undefined" @click="onboarding.restart(); navigationOpen = false"><svg class="nav-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="3" y="4" width="18" height="16" rx="2" /><path d="m10 8 6 4-6 4z" /></svg><span>動畫導覽</span></NuxtLink>
            <NuxtLink to="/journals" :aria-current="route.path === '/journals' ? 'page' : undefined" @click.prevent="openJournalList"><svg class="nav-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M4 4h6a3 3 0 0 1 3 3v14a3 3 0 0 0-3-3H4zM13 7a3 3 0 0 1 3-3h4v14h-4a3 3 0 0 0-3 3" /></svg><span>覺察日記</span></NuxtLink>
            <NuxtLink to="/strengths" :aria-current="route.path === '/strengths' ? 'page' : undefined" @click="navigationOpen = false"><svg class="nav-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m12 3 2.5 6.5L21 12l-6.5 2.5L12 21l-2.5-6.5L3 12l6.5-2.5z" /></svg><span>看見我的力量</span></NuxtLink>
            <button v-if="authUser && !editingName" type="button" @click="startEditingName"><svg class="nav-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m15 4 5 5M4 20l5-1L20 8a2 2 0 0 0-5-5L4 14z" /></svg><span>修改批評者名稱</span></button>
            <form v-else-if="authUser && editingName" class="critic-name-editor" @submit.prevent="saveName">
              <label for="critic-name-input">內在批評者的名稱</label>
              <input id="critic-name-input" v-model="nameDraft" maxlength="64" autocomplete="off" :disabled="savingName" @input="nameError = ''">
              <p v-if="nameError" role="alert">{{ nameError }}</p>
              <div class="critic-name-actions">
                <button type="button" :disabled="savingName" @click="editingName = false">取消</button>
                <button type="submit" :disabled="savingName">{{ savingName ? '儲存中…' : '儲存' }}</button>
              </div>
            </form>
            <button v-if="authUser" type="button" @click="handleLogout"><svg class="nav-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M9 4H4v16h5M9 12h12m-4-4 4 4-4 4" /></svg><span>登出</span></button>
            <button v-if="authUser" class="delete-account-action" type="button" :disabled="deletingAccount" @click="navigationOpen = false; deleteAccountConfirmOpen = true"><svg class="nav-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3 6h18M8 6V4h8v2m3 0-1 14H6L5 6m4 4v6m6-6v6" /></svg><span>刪除帳號與所有資料</span></button>
            <p v-if="accountDeleteError" class="account-delete-error" role="alert">{{ accountDeleteError }}</p>
          </nav>
        </div>
      </div>
    </header>

    <NuxtPage />

    <footer class="site-footer">
      <NuxtLink to="/privacy">隱私權政策</NuxtLink>
      <span aria-hidden="true">·</span>
      <a href="mailto:chloeysshi.work@gmail.com">聯絡我們</a>
      <span class="footer-note">自我覺察工具，非心理診斷或治療服務</span>
    </footer>

    <div v-if="deleteAccountConfirmOpen" class="journal-modal-backdrop" role="presentation">
      <section class="journal-modal" role="alertdialog" aria-modal="true" aria-labelledby="account-delete-title" aria-describedby="account-delete-description" :aria-busy="deletingAccount">
        <p class="section-kicker">永久刪除帳號</p>
        <h2 id="account-delete-title">確定要刪除帳號與所有資料嗎？</h2>
        <p id="account-delete-description" class="account-delete-warning">此操作無法復原。你的帳號、所有覺察日記與力量紀錄都會永久刪除，之後也無法找回。</p>
        <p v-if="accountDeleteError" role="alert">{{ accountDeleteError }}</p>
        <div class="journal-modal-actions">
          <button type="button" class="secondary" autofocus :disabled="deletingAccount" @click="deleteAccountConfirmOpen = false">取消</button>
          <button type="button" class="account-delete-confirm" :disabled="deletingAccount" @click="handleDeleteAccount">{{ deletingAccount ? '正在永久刪除…' : '確認永久刪除' }}</button>
        </div>
      </section>
    </div>
  </main>
</template>

<style scoped>
.sound-wrap { position:relative; }
.sound-tip { position:absolute; top:calc(100% + 10px); right:-6px; z-index:31; display:grid; gap:8px; width:200px; padding:12px 30px 12px 12px; border:2px solid var(--color-brand-ink); border-radius:12px; background:var(--color-brand-surface); box-shadow:4px 4px 0 var(--color-brand-accent); color:var(--color-brand-ink); font-size:.82rem; }
.sound-tip::before { position:absolute; top:-7px; right:16px; width:10px; height:10px; border-top:2px solid var(--color-brand-ink); border-left:2px solid var(--color-brand-ink); background:var(--color-brand-surface); content:''; transform:rotate(45deg); }
.sound-tip-close { position:absolute; top:4px; right:7px; border:0; background:transparent; color:inherit; font-size:1.1rem; cursor:pointer; }
.sound-tip-action { justify-self:start; border:0; padding:4px 9px; border-radius:999px; background:var(--color-brand-accent); color:var(--color-brand-ink); font:inherit; font-weight:700; cursor:pointer; }
.site-footer { position:relative; z-index:2; display:flex; align-items:center; justify-content:center; flex-wrap:wrap; gap:10px 14px; padding:18px 20px 24px; border-top:1px solid var(--color-brand-overlay); color:var(--color-brand-muted); font-size:.82rem; text-align:center; }
.site-footer a { color:var(--color-brand-ink); text-decoration:underline; text-underline-offset:3px; }
.footer-note { flex-basis:100%; font-size:.75rem; }
.account-delete-warning { padding:12px; border-left:4px solid #a62f2f; background:#fff1ef; color:#762323 !important; font-weight:700; }
.account-delete-confirm { box-sizing:border-box; min-height:44px; margin:0; padding:0 16px; border:2px solid #762323; border-radius:12px; background:#a62f2f; color:white; font-size:.85rem; font-weight:700; cursor:pointer; }
.account-delete-confirm:disabled { opacity:.65; cursor:wait; }
.main-nav { width:min(208px,calc(100vw - 24px)); }
.main-nav.main-nav-editing { width:min(250px,calc(100vw - 24px)); }
.main-nav > :is(a,button) { display:flex; align-items:center; gap:10px; }
.main-nav .nav-icon { flex-shrink:0; }
.main-nav > :is(a,button) span { white-space:nowrap; }
</style>
