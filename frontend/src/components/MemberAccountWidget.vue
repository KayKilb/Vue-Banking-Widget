<script setup>
import { ref, computed, onMounted } from 'vue'

const props = defineProps({
  memberName: { type: String, default: 'Kaylene Hess' },
  memberNumber: { type: String, default: '•••• 4821' }
})

onMounted(() => {
  window.googleTranslateElementInit = () => {
    new window.google.translate.TranslateElement(
      {
        pageLanguage: 'en',
        includedLanguages: 'en,es,vi,hmn',
        layout: window.google.translate.TranslateElement.InlineLayout.SIMPLE
      },
      'google_translate_element'
    )
  }

  if (!document.getElementById('google-translate-script')) {
    const script = document.createElement('script')
    script.id = 'google-translate-script'
    script.src = "https://translate.google.com/translate_a/element.js?cb=googleTranslateElementInit"
    script.async = true
    document.body.appendChild(script)
  }
})

const sectionsOpen = ref({ accounts: true, transfer: true, activity: true })
const toggleSection = (key) => { sectionsOpen.value[key] = !sectionsOpen.value[key] }

const accounts = ref([
  { id: 'chk-01', type: 'deposit', name: 'Bills & Expenses (Classic Checking)', number: 'x1042', balance: 15825.50, rateLabel: '0.15% APY' },
  { id: 'chk-02', type: 'deposit', name: 'Entertainment (Free Checking)', number: 'x1088', balance: 5000.00, rateLabel: '0.00% APY' },
  { id: 'sav-03', type: 'deposit', name: 'CC Payoff Fund (Share Savings)', number: 'x1001', balance: 10250.00, rateLabel: '0.30% APY' },
  { id: 'sav-04', type: 'deposit', name: 'TTCU LevelUp Savings', number: 'x2045', balance: 40620.00, rateLabel: '3.00% APY' },
  { id: 'loan-05', type: 'loan', name: 'TTCU Auto Loan', number: 'x4410', balance: 20587.00, rateLabel: '3.00% APR' },
  { id: 'cc-06', type: 'credit', name: 'TTCU Visa Platinum', number: 'x8831', balance: 1420.75, rateLabel: '14.99% APR' },
  { id: 'cc-07', type: 'credit', name: 'TTCU Visa CashBack', number: 'x9104', balance: 485.20, rateLabel: '17.49% APR' }
])

const transactions = ref([
  { id: 1, date: 'Dec 21', merchant: 'Dulce Vida Cafe - Tulsa', amount: -7.48, status: 'Pending' },
  { id: 2, date: 'Dec 19', merchant: 'QuikTrip #0042 - Tulsa', amount: -42.18, status: 'Posted' },
  { id: 3, date: 'Dec 18', merchant: 'The Hulett Collection, Fine Art - Tulsa', amount: -3500.85, status: 'Posted' },
  { id: 4, date: 'Dec 15', merchant: 'Direct Deposit - TTCU Payroll', amount: 3333.00, status: 'Posted' },
  { id: 5, date: 'Dec 14', merchant: 'TTCU Auto Loan Payment', amount: -385.00, status: 'Posted' },
  { id: 6, date: 'Dec 12', merchant: 'Reasor’s Foods - Tulsa', amount: -218.64, status: 'Posted' },
  { id: 7, date: 'Dec 10', merchant: 'Member Rewards Dividend - TTCU', amount: 12.94, status: 'Posted' },
  { id: 8, date: 'Dec 08', merchant: 'Barnes and Noble - Tulsa', amount: -89.50, status: 'Posted' }
])

const fromAccount = ref('')
const toAccount = ref('')
const transferAmount = ref('')
const feedbackMessage = ref('')
const feedbackType = ref('')

const depositAccounts = computed(() => accounts.value.filter(acc => acc.type === 'deposit'))
const checkingAccounts = computed(() => accounts.value.filter(acc => acc.id.startsWith('chk')))
const savingsAccounts = computed(() => accounts.value.filter(acc => acc.id.startsWith('sav')))
const loanAndCreditAccounts = computed(() => accounts.value.filter(acc => acc.type === 'loan' || acc.type === 'credit'))

const totalBalance = computed(() =>
  depositAccounts.value.reduce((sum, acc) => sum + acc.balance, 0).toLocaleString('en-US', { style: 'currency', currency: 'USD' })
)
const isBsaFlagged = computed(() => Number(transferAmount.value) >= 10000)

function submitTransfer() {
  const amount = parseFloat(transferAmount.value)
  feedbackMessage.value = ''

  if (!fromAccount.value || !toAccount.value) {
    feedbackType.value = 'error'
    feedbackMessage.value = 'Please select both a source deposit account and a destination.'
    return
  }
  if (isNaN(amount) || amount <= 0) {
    feedbackType.value = 'error'
    feedbackMessage.value = 'Please enter a valid transfer amount greater than $0.00.'
    return
  }
  if (fromAccount.value === toAccount.value) {
    feedbackType.value = 'error'
    feedbackMessage.value = 'Source and destination accounts must be different.'
    return
  }

  const source = accounts.value.find(a => a.id === fromAccount.value)
  const dest = accounts.value.find(a => a.id === toAccount.value)
  const isDebtPayment = dest.type === 'credit' || dest.type === 'loan'

  if (amount > source.balance) {
    feedbackType.value = 'error'
    feedbackMessage.value = 'Insufficient funds in the selected source account.'
    return
  }
  if (isDebtPayment && amount > dest.balance) {
    feedbackType.value = 'error'
    feedbackMessage.value = `Payment cannot exceed the current balance of $${dest.balance.toFixed(2)}.`
    return
  }

  source.balance -= amount
  if (isDebtPayment) {
    dest.balance -= amount
  } else {
    dest.balance += amount
  }

  const activityTitle = dest.type === 'loan'
    ? `Loan Payment (${source.number} → ${dest.number})`
    : dest.type === 'credit'
      ? `Card Payment (${source.number} → ${dest.number})`
      : `Internal Transfer (${source.number} → ${dest.number})`

  transactions.value.unshift({
    id: Date.now(),
    date: 'Today',
    merchant: activityTitle,
    amount: dest.id === 'chk-01' ? amount : -amount,
    status: amount >= 10000 ? 'BSA Review Logged' : 'Completed'
  })

  feedbackType.value = 'success'
  feedbackMessage.value = amount >= 10000
    ? `Transfer of $${amount.toFixed(2)} processed and flagged for standard BSA compliance logging.`
    : isDebtPayment
      ? `Successfully posted $${amount.toFixed(2)} payment to ${dest.name}.`
      : `Successfully transferred $${amount.toFixed(2)} to ${dest.name}.`
  transferAmount.value = ''
}
</script>

<template>
  <section class="ttcu-widget" aria-labelledby="widget-heading">
    <header class="widget-header">
      <div class="header-left">
        <img src="/TTCU.webp" alt="TTCU Federal Credit Union" class="brand-logo" />
        <div>
          <span class="badge">Digital Banking</span>
          <h2 id="widget-heading">Account Overview</h2>
          <p class="subtitle">Welcome back, {{ memberName }} (Member {{ memberNumber }})</p>
        </div>
      </div>
      <div class="header-right">
        <div id="google_translate_element" class="translate-slot"></div>
        <div class="total-box">
          <span class="label">Available Balance</span>
          <strong class="total-amount">{{ totalBalance }}</strong>
        </div>
      </div>
    </header>

    <div class="collapsible-section">
      <button type="button" class="section-toggle" :aria-expanded="sectionsOpen.accounts" @click="toggleSection('accounts')">
        <span>Accounts, Loans & Credit Cards ({{ accounts.length }})</span>
        <span class="chevron" :class="{ open: sectionsOpen.accounts }" aria-hidden="true">▾</span>
      </button>

      <div v-show="sectionsOpen.accounts" class="accounts-rows">
        <div class="accounts-grid" role="list">
          <article v-for="acc in checkingAccounts" :key="acc.id" :class="['account-card', acc.type]" role="listitem">
            <div class="acc-top">
              <h3>{{ acc.name }}</h3>
              <span class="rate-pill deposit" tabindex="0">
                {{ acc.rateLabel }}
                <span class="tooltip" role="tooltip">APY = Annual Percentage Yield. Total yearly dividend return including compounding.</span>
              </span>
            </div>
            <p class="acc-num">Account {{ acc.number }}</p>
            <p class="acc-bal">{{ acc.balance.toLocaleString('en-US', { style: 'currency', currency: 'USD' }) }}</p>
          </article>
        </div>

        <div class="accounts-grid" role="list">
          <article v-for="acc in savingsAccounts" :key="acc.id" :class="['account-card', acc.type]" role="listitem">
            <div class="acc-top">
              <h3>{{ acc.name }}</h3>
              <span class="rate-pill deposit" tabindex="0">
                {{ acc.rateLabel }}
                <span class="tooltip" role="tooltip">APY = Annual Percentage Yield. Total yearly dividend return including compounding.</span>
              </span>
            </div>
            <p class="acc-num">Account {{ acc.number }}</p>
            <p class="acc-bal">{{ acc.balance.toLocaleString('en-US', { style: 'currency', currency: 'USD' }) }}</p>
          </article>
        </div>

        <div class="accounts-grid three-col" role="list">
          <article v-for="acc in loanAndCreditAccounts" :key="acc.id" :class="['account-card', acc.type]" role="listitem">
            <div class="acc-top">
              <h3>{{ acc.name }}</h3>
              <span class="rate-pill debt" tabindex="0">
                {{ acc.rateLabel }}
                <span class="tooltip" role="tooltip">
                  {{ acc.type === 'loan' ? 'APR = Annual Percentage Rate. Fixed interest rate on your auto loan.' : 'APR = Annual Percentage Rate. Interest rate charged on carried card balances.' }}
                </span>
              </span>
            </div>
            <p class="acc-num">{{ acc.type === 'credit' ? 'Card' : 'Loan' }} {{ acc.number }}</p>
            <p class="acc-bal">
              {{ acc.balance.toLocaleString('en-US', { style: 'currency', currency: 'USD' }) }}
              <span class="bal-note">{{ acc.type === 'loan' ? 'Remaining Principal' : 'Current Balance' }}</span>
            </p>
          </article>
        </div>
      </div>
    </div>

    <div class="widget-body-grid">
      <div class="panel-card">
        <button type="button" class="section-toggle compact" :aria-expanded="sectionsOpen.transfer" @click="toggleSection('transfer')">
          <span>Transfers & Payments</span>
          <span class="chevron" :class="{ open: sectionsOpen.transfer }" aria-hidden="true">▾</span>
        </button>

        <form v-show="sectionsOpen.transfer" class="panel-body" @submit.prevent="submitTransfer" novalidate>
          <div class="form-group">
            <label for="from-acc" class="sr-only">Transfer From (Checking or Savings)</label>
            <select id="from-acc" v-model="fromAccount" :class="{ placeholder: !fromAccount }">
              <option value="" disabled>Transfer From (Checking or Savings)</option>
              <option v-for="acc in depositAccounts" :key="acc.id" :value="acc.id">
                {{ acc.name }} ({{ acc.number }}) — ${{ acc.balance.toLocaleString('en-US', { minimumFractionDigits: 2 }) }}
              </option>
            </select>
          </div>

          <div class="form-group">
            <label for="to-acc" class="sr-only">Pay To (Account, Loan, or Card)</label>
            <select id="to-acc" v-model="toAccount" :class="{ placeholder: !toAccount }">
              <option value="" disabled>Pay To (Account, Loan, or Card)</option>
              <option v-for="acc in accounts" :key="acc.id" :value="acc.id">
                {{ acc.name }} ({{ acc.number }})
              </option>
            </select>
          </div>

          <div class="form-group amount-wrapper">
            <label for="amount-input" class="sr-only">0.00</label>
            <span class="currency-prefix" aria-hidden="true">$</span>
            <input id="amount-input" v-model="transferAmount" type="number" step="0.01" min="0.01" placeholder="0.00" />
          </div>

          <p v-if="isBsaFlagged" class="bsa-notice" role="status">
            Note: Transfers of $10,000+ trigger automated Bank Secrecy Act (BSA) audit logging.
          </p>

          <button type="submit" class="btn-primary">Complete Transfer</button>
          <p v-if="feedbackMessage" :class="['feedback', feedbackType]" role="alert">{{ feedbackMessage }}</p>
        </form>
      </div>

      <div class="panel-card">
        <button type="button" class="section-toggle compact" :aria-expanded="sectionsOpen.activity" @click="toggleSection('activity')">
          <span>Recent Activity</span>
          <span class="chevron" :class="{ open: sectionsOpen.activity }" aria-hidden="true">▾</span>
        </button>

        <div v-show="sectionsOpen.activity" class="panel-body">
          <ul class="tx-list">
            <li v-for="tx in transactions" :key="tx.id" class="tx-item">
              <div>
                <strong>{{ tx.merchant }}</strong>
                <span class="tx-meta">{{ tx.date }} • {{ tx.status }}</span>
              </div>
              <span :class="['tx-amt', tx.amount >= 0 ? 'positive' : '']">
                {{ tx.amount >= 0 ? '+' : '' }}{{ tx.amount.toLocaleString('en-US', { style: 'currency', currency: 'USD' }) }}
              </span>
            </li>
          </ul>
        </div>
      </div>
    </div>
  </section>
</template>

<style scoped>
.ttcu-widget { max-width: 920px; margin: 2rem auto; background: #fff; border-radius: 12px; box-shadow: 0 4px 16px rgba(0, 38, 62, 0.08); overflow: hidden; border: 1px solid #dce3ea; }
.widget-header { background: linear-gradient(135deg, #003b49 0%, #006747 100%); color: #fff; padding: 1.5rem 2rem; display: flex; flex-wrap: wrap; justify-content: space-between; align-items: center; gap: 1rem; }
.header-left { display: flex; align-items: center; gap: 1rem; }
.brand-logo {
  height: 48px;
  width: auto;
  background: rgba(255, 255, 255, 0.14);
  border: 1px solid rgba(255, 255, 255, 0.25);
  padding: 0.4rem 0.7rem;
  border-radius: 10px;
  filter: brightness(0) invert(1);
}
.badge { background: rgba(255,255,255,0.18); padding: 0.25rem 0.65rem; border-radius: 999px; font-size: 0.75rem; font-weight: 600; letter-spacing: 0.03em; }
.widget-header h2 { margin: 0.4rem 0 0.2rem; font-size: 1.5rem; }
.subtitle { margin: 0; opacity: 0.9; font-size: 0.9rem; }
.header-right { display: flex; flex-direction: column; align-items: flex-end; gap: 0.45rem; }
.translate-slot :deep(.goog-te-gadget-simple) { background: transparent !important; border: none !important; padding: 0 !important; font-size: 0.85rem !important; font-family: inherit !important; }
.translate-slot :deep(.goog-te-gadget-icon) { display: none !important; }
.translate-slot :deep(.goog-te-gadget-simple a),
.translate-slot :deep(.goog-te-gadget-simple span) { color: #ffffff !important; text-decoration: underline !important; font-weight: 600 !important; border: none !important; }
.total-box { text-align: right; }
.total-box .label { display: block; font-size: 0.8rem; opacity: 0.85; }
.total-amount { font-size: 1.75rem; }
.collapsible-section { border-bottom: 1px solid #eef2f6; }
.section-toggle { width: 100%; background: #f8fafc; border: none; padding: 0.95rem 2rem; display: flex; justify-content: space-between; align-items: center; font-size: 1.05rem; font-weight: 700; color: #003b49; cursor: pointer; text-align: left; }
.section-toggle:hover { background: #f1f5f9; }
.section-toggle.compact { padding: 0.9rem 1.25rem; border-bottom: 1px solid #eef2f6; border-radius: 8px 8px 0 0; }
.chevron { font-size: 1.1rem; transition: transform 0.2s ease; display: inline-block; }
.chevron.open { transform: rotate(180deg); }
.accounts-rows { display: flex; flex-direction: column; gap: 1rem; padding: 1.25rem 2rem 1.5rem; }
.accounts-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 1rem; }
@media (min-width: 820px) {
  .accounts-grid.three-col { grid-template-columns: repeat(3, 1fr); }
}
.account-card { border: 1px solid #e1e7ed; border-left: 4px solid #006747; border-radius: 8px; padding: 1rem 1.25rem; background: #fafbfc; }
.account-card.credit, .account-card.loan { border-left-color: #003b49; }
.acc-top { display: flex; justify-content: space-between; align-items: center; gap: 0.5rem; }
.acc-top h3 { margin: 0; font-size: 1rem; color: #003b49; }
.rate-pill { position: relative; font-size: 0.75rem; font-weight: 700; padding: 0.2rem 0.5rem; border-radius: 4px; cursor: help; white-space: nowrap; }
.rate-pill.deposit { background: #e6f4ee; color: #006747; }
.rate-pill.debt { background: #e8eff5; color: #003b49; }
.tooltip { visibility: hidden; opacity: 0; position: absolute; bottom: 130%; right: 0; width: 230px; white-space: normal; background: #0f172a; color: #fff; font-size: 0.72rem; font-weight: 400; line-height: 1.35; padding: 0.5rem 0.65rem; border-radius: 6px; box-shadow: 0 4px 12px rgba(0, 0, 0, 0.18); z-index: 10; transition: opacity 0.15s ease; pointer-events: none; }
.rate-pill:hover .tooltip, .rate-pill:focus .tooltip { visibility: visible; opacity: 1; }
.acc-num { margin: 0.25rem 0 0.75rem; color: #5c6c7c; font-size: 0.85rem; }
.acc-bal { margin: 0; font-size: 1.4rem; font-weight: 700; color: #1a2530; }
.bal-note { display: block; font-size: 0.75rem; font-weight: 500; color: #64748b; margin-top: 0.15rem; }
.widget-body-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); gap: 1.5rem; padding: 1.5rem 2rem 2rem; align-items: start; }
.panel-card { border: 1px solid #e1e7ed; border-radius: 8px; background: #fff; }
.panel-body { padding: 1.25rem; }
.sr-only { position: absolute; width: 1px; height: 1px; padding: 0; margin: -1px; overflow: hidden; clip: rect(0, 0, 0, 0); border: 0; }
.form-group { margin-bottom: 0.85rem; }
select, input { width: 100%; padding: 0.65rem 0.85rem; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 0.92rem; color: #1e293b; background-color: #f8fafc; box-sizing: border-box; transition: all 0.15s ease; }
select.placeholder { color: #64748b; font-weight: 500; }
select:hover, input:hover { border-color: #94a3b8; background-color: #fff; }
select:focus, input:focus { outline: none; border-color: #006747; background-color: #fff; box-shadow: 0 0 0 3px rgba(0, 103, 71, 0.14); }
.amount-wrapper { position: relative; }
.currency-prefix { position: absolute; left: 0.85rem; top: 50%; transform: translateY(-50%); color: #64748b; font-weight: 600; font-size: 0.95rem; pointer-events: none; }
.amount-wrapper input { padding-left: 1.65rem; }
.btn-primary { width: 100%; background: #006747; color: #fff; border: none; padding: 0.75rem; border-radius: 8px; font-size: 0.95rem; font-weight: 600; cursor: pointer; }
.btn-primary:hover { background: #005037; }
.bsa-notice { background: #fff8e6; border-left: 3px solid #d9822b; padding: 0.55rem 0.75rem; font-size: 0.82rem; color: #6b4200; margin-bottom: 0.85rem; border-radius: 4px; }
.feedback { margin-top: 0.75rem; padding: 0.6rem 0.75rem; border-radius: 6px; font-size: 0.85rem; }
.feedback.error { background: #fdecea; color: #a61d24; }
.feedback.success { background: #e6f4ee; color: #005a3c; }
.tx-list { list-style: none; padding: 0; margin: 0; }
.tx-item { display: flex; justify-content: space-between; align-items: flex-start; padding: 0.75rem 0; border-bottom: 1px solid #eef2f6; gap: 1.25rem; }
.tx-item > div { flex: 1; min-width: 0; }
.tx-item:first-child { padding-top: 0; }
.tx-item:last-child { border-bottom: none; padding-bottom: 0; }
.tx-item strong { color: #006747; font-weight: 700; display: block; line-height: 1.3; }
.tx-meta { display: block; font-size: 0.8rem; color: #64748b; margin-top: 0.15rem; }
.tx-amt { font-weight: 600; color: #1e293b; white-space: nowrap; }
.tx-amt.positive { color: #006747; }
</style>
