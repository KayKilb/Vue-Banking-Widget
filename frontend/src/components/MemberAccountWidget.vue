<script setup>
import { ref, computed } from 'vue'

const props = defineProps({
  memberName: { type: String, default: 'Andrew Jarrett' },
  memberNumber: { type: String, default: '•••• 4821' }
})

const accounts = ref([
  { id: 'chk-01', name: 'TTCU Kasasa Cash Checking', number: 'x1042', balance: 4825.50, apy: '3.25% APY' },
  { id: 'sav-02', name: 'Primary Share Savings', number: 'x1001', balance: 18450.00, apy: '1.15% APY' }
])

const transactions = ref([
  { id: 1, date: 'Dec 18', merchant: 'QuikTrip #0042 - Tulsa', amount: -42.18, status: 'Posted' },
  { id: 2, date: 'Dec 15', merchant: 'Direct Deposit - Payroll', amount: 2450.00, status: 'Posted' },
  { id: 3, date: 'Dec 12', merchant: 'Reasor’s Foods', amount: -118.64, status: 'Posted' }
])

const fromAccount = ref('sav-02')
const toAccount = ref('chk-01')
const transferAmount = ref('')
const feedbackMessage = ref('')
const feedbackType = ref('')

const totalBalance = computed(() =>
  accounts.value.reduce((sum, acc) => sum + acc.balance, 0).toLocaleString('en-US', { style: 'currency', currency: 'USD' })
)

const isBsaFlagged = computed(() => Number(transferAmount.value) >= 10000)

function submitTransfer() {
  const amount = parseFloat(transferAmount.value)
  feedbackMessage.value = ''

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

  if (amount > source.balance) {
    feedbackType.value = 'error'
    feedbackMessage.value = 'Insufficient funds in the selected source account.'
    return
  }

  source.balance -= amount
  dest.balance += amount
  transactions.value.unshift({
    id: Date.now(),
    date: 'Today',
    merchant: `Internal Transfer (${source.number} → ${dest.number})`,
    amount: dest.id === 'chk-01' ? amount : -amount,
    status: amount >= 10000 ? 'BSA Review Logged' : 'Completed'
  })

  feedbackType.value = 'success'
  feedbackMessage.value = amount >= 10000
    ? `Transfer of $${amount.toFixed(2)} processed and flagged for standard BSA compliance logging.`
    : `Successfully transferred $${amount.toFixed(2)} to ${dest.name}.`
  transferAmount.value = ''
}
</script>

<template>
  <section class="ttcu-widget" aria-labelledby="widget-heading">
    <header class="widget-header">
      <div>
        <span class="badge">Alkami ORB Widget • Iris UI</span>
        <h2 id="widget-heading">Member Account Summary</h2>
        <p class="subtitle">Welcome back, {{ memberName }} (Member {{ memberNumber }})</p>
      </div>
      <div class="total-box">
        <span class="label">Total Relationship Balance</span>
        <strong class="total-amount">{{ totalBalance }}</strong>
      </div>
    </header>

    <div class="accounts-grid" role="list">
      <article v-for="acc in accounts" :key="acc.id" class="account-card" role="listitem">
        <div class="acc-top">
          <h3>{{ acc.name }}</h3>
          <span class="apy-pill">{{ acc.apy }}</span>
        </div>
        <p class="acc-num">Account {{ acc.number }}</p>
        <p class="acc-bal">{{ acc.balance.toLocaleString('en-US', { style: 'currency', currency: 'USD' }) }}</p>
      </article>
    </div>

    <div class="widget-body-grid">
      <form class="transfer-panel" @submit.prevent="submitTransfer" novalidate>
        <h3>Quick Internal Transfer</h3>

        <div class="form-group">
          <label for="from-acc">From Account</label>
          <select id="from-acc" v-model="fromAccount">
            <option v-for="acc in accounts" :key="acc.id" :value="acc.id">
              {{ acc.name }} ({{ acc.number }}) - ${{ acc.balance.toFixed(2) }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="to-acc">To Account</label>
          <select id="to-acc" v-model="toAccount">
            <option v-for="acc in accounts" :key="acc.id" :value="acc.id">
              {{ acc.name }} ({{ acc.number }})
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="amount-input">Amount (USD)</label>
          <input id="amount-input" v-model="transferAmount" type="number" step="0.01" min="0.01" placeholder="0.00" />
        </div>

        <p v-if="isBsaFlagged" class="bsa-notice" role="status">
          Note: Transfers of $10,000+ trigger automated Bank Secrecy Act (BSA) audit logging.
        </p>

        <button type="submit" class="btn-primary">Submit Transfer</button>

        <p v-if="feedbackMessage" :class="['feedback', feedbackType]" role="alert">
          {{ feedbackMessage }}
        </p>
      </form>

      <div class="activity-panel">
        <h3>Recent Activity</h3>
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
  </section>
</template>

<style scoped>
.ttcu-widget { max-width: 920px; margin: 2rem auto; background: #fff; border-radius: 12px; box-shadow: 0 4px 16px rgba(0, 38, 62, 0.08); overflow: hidden; border: 1px solid #dce3ea; }
.widget-header { background: linear-gradient(135deg, #003b49 0%, #006747 100%); color: #fff; padding: 1.5rem 2rem; display: flex; flex-wrap: wrap; justify-content: space-between; align-items: center; gap: 1rem; }
.badge { background: rgba(255,255,255,0.18); padding: 0.25rem 0.65rem; border-radius: 999px; font-size: 0.75rem; font-weight: 600; letter-spacing: 0.03em; }
.widget-header h2 { margin: 0.4rem 0 0.2rem; font-size: 1.5rem; }
.subtitle { margin: 0; opacity: 0.9; font-size: 0.9rem; }
.total-box { text-align: right; }
.total-box .label { display: block; font-size: 0.8rem; opacity: 0.85; }
.total-amount { font-size: 1.75rem; }
.accounts-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(260px, 1fr)); gap: 1rem; padding: 1.5rem 2rem 0.5rem; }
.account-card { border: 1px solid #e1e7ed; border-left: 4px solid #006747; border-radius: 8px; padding: 1rem 1.25rem; background: #fafbfc; }
.acc-top { display: flex; justify-content: space-between; align-items: center; gap: 0.5rem; }
.acc-top h3 { margin: 0; font-size: 1rem; color: #003b49; }
.apy-pill { background: #e6f4ee; color: #006747; font-size: 0.75rem; font-weight: 700; padding: 0.2rem 0.5rem; border-radius: 4px; }
.acc-num { margin: 0.25rem 0 0.75rem; color: #5c6c7c; font-size: 0.85rem; }
.acc-bal { margin: 0; font-size: 1.4rem; font-weight: 700; color: #1a2530; }
.widget-body-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); gap: 1.5rem; padding: 1.5rem 2rem 2rem; }
.transfer-panel, .activity-panel { border: 1px solid #e1e7ed; border-radius: 8px; padding: 1.25rem; }
h3 { margin-top: 0; color: #003b49; font-size: 1.1rem; }
.form-group { margin-bottom: 0.9rem; }
label { display: block; font-size: 0.85rem; font-weight: 600; color: #2c3e50; margin-bottom: 0.3rem; }
select, input { width: 100%; padding: 0.55rem 0.75rem; border: 1px solid #bcc7d2; border-radius: 6px; font-size: 0.95rem; box-sizing: border-box; }
select:focus, input:focus { outline: 2px solid #006747; border-color: #006747; }
.btn-primary { width: 100%; background: #006747; color: #fff; border: none; padding: 0.7rem; border-radius: 6px; font-size: 0.95rem; font-weight: 600; cursor: pointer; }
.btn-primary:hover { background: #005037; }
.bsa-notice { background: #fff8e6; border-left: 3px solid #d9822b; padding: 0.5rem 0.75rem; font-size: 0.82rem; color: #6b4200; margin-bottom: 0.9rem; }
.feedback { margin-top: 0.75rem; padding: 0.6rem 0.75rem; border-radius: 6px; font-size: 0.85rem; }
.feedback.error { background: #fdecea; color: #a61d24; }
.feedback.success { background: #e6f4ee; color: #005a3c; }
.tx-list { list-style: none; padding: 0; margin: 0; }
.tx-item { display: flex; justify-content: space-between; align-items: center; padding: 0.75rem 0; border-bottom: 1px solid #eef2f6; gap: 0.75rem; }
.tx-item:last-child { border-bottom: none; }
.tx-item { display: flex; justify-content: space-between; align-items: center; padding: 0.75rem 0; border-bottom: 1px solid #eef2f6; gap: 0.75rem; }
.tx-item:last-child { border-bottom: none; }
.tx-item strong { color: #006747; font-weight: 700; }
.tx-meta { display: block; font-size: 0.8rem; color: #64748b; margin-top: 0.15rem; }
.tx-amt { font-weight: 600; color: #1e293b; }
.tx-amt.positive { color: #006747; }
</style>
