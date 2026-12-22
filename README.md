# TTCU Digital Banking Widget (Alkami Iris & C#/.NET Microservice Demo)

A modular, WCAG-accessible **Member Account Summary, Quick Transfer, & Card Payment** widget built with **Vue 3 (Composition API)**, **Alkami Iris UI design tokens**, and a companion **C# / .NET Web API** controller.

---

## Key Capabilities

* **Multi-Account Portfolio Summary:** Displays **5 deposit accounts** (Kasasa Cash Checking, Primary Share Savings, High-Yield Money Market, 12-Month Share Certificate, Holiday Club Savings) alongside **2 credit card accounts** (Platinum Rewards Visa, Cash Back Visa Signature).
* **Smart Cash vs. Debt Separation:** Automatically sums only deposit accounts (`type: 'deposit'`) into the **Total Deposit Balance** header so credit card balances do not inflate available cash totals.
* **Accessible APY & APR Footnote Tooltips:** Distinguishes dividend-earning deposit rates (**APY**) from carried credit card interest rates (**APR**) using color-coded badges (`#006747` TTCU Green vs. `#003b49` Navy) paired with hover and keyboard-focusable (`tabindex="0"`) `role="tooltip"` explanations.
* **Context-Aware Transfers & Card Payments:**
  * Restricts the **"From Deposit Account"** selector to deposit accounts only so credit cards cannot be used as funding sources.
  * Automatically switches math and ledger labels depending on the destination: transferring to a deposit account **adds** to the balance (`Internal Transfer`), whereas paying a credit card **subtracts** from the card balance (`Card Payment`) and blocks overpayments.
* **Bank Secrecy Act (BSA) Compliance Flagging:** Dynamically detects transfers of **\$10,000 or more**, displays a live `role="status"` compliance notice before submission, and tags the resulting ledger entry as `BSA Review Logged`.
* **Real-Time Activity Ledger:** Prepends new transfers and card payments to the top of the **Recent Activity** feed with high-contrast TTCU Green merchant titles and formatted currency deltas.

---

## Repository Structure

```text
Vue-Banking-Widget/
├── frontend/
│   ├── index.html                              # Loads Alkami Iris foundation & component stylesheets
│   └── src/
│       ├── App.vue                             # Host container mounting the banking widget
│       └── components/
│           └── MemberAccountWidget.vue         # Core Vue 3 SFC (state, validation, UI, scoped CSS)
└── backend-api/
    └── Controllers/
        └── AccountsController.cs               # C# / ASP.NET Core REST API mirroring widget DTOs
```

---

## How the Code Works (Architecture & Function Breakdown)

### 1. Frontend Component (`frontend/src/components/MemberAccountWidget.vue`)

#### Props & Reactive State (`<script setup>`)
* **`defineProps`**: Accepts `memberName` (defaulting to `'Andrew Jarrett'`) and `memberNumber` (defaulting to `'•••• 4821'`), allowing the host portal to inject authenticated member context at runtime.
* **`accounts` (`ref`)**: Stores the array of 7 account objects. Each object includes `id`, `type` (`'deposit'` or `'credit'`), `name`, `number`, `balance`, and `rateLabel`.
* **`transactions` (`ref`)**: Holds the chronological array of local merchant and payroll activity items rendered in the activity panel.

#### Computed Properties (Derived State)
* **`depositAccounts`**: Filters `accounts.value` where `acc.type === 'deposit'`. This feeds the **"From Deposit Account"** `<select>` dropdown so credit cards only appear as payment destinations.
* **`totalBalance`**: Uses `.reduce()` across `depositAccounts.value` to sum liquid cash balances and formats the result via `toLocaleString('en-US', { style: 'currency', currency: 'USD' })`.
* **`isBsaFlagged`**: Reactively evaluates `Number(transferAmount.value) >= 10000` on every keystroke to toggle the amber BSA audit notice in the UI.

#### Core Transaction Handler (`submitTransfer()`)
When the user submits the transfer form (`@submit.prevent="submitTransfer"`), `submitTransfer()` executes a sequential validation and ledger pipeline:
1. **Input & Rule Validation:**
   * Verifies `amount` is a valid number greater than `$0.00`.
   * Prevents self-transfers (`fromAccount.value === toAccount.value`).
   * Checks `amount > source.balance` to prevent overdrafts.
   * Checks `dest.type === 'credit' && amount > dest.balance` to prevent overpaying a credit card balance.
2. **Balance Mutation:**
   * Deducts `amount` from `source.balance`.
   * If `dest.type === 'credit'`, subtracts `amount` from `dest.balance` to reduce debt; otherwise, adds `amount` to `dest.balance`.
3. **Ledger & Audit Logging:**
   * Calls `transactions.value.unshift(...)` to insert a new transaction record at the top of the feed, labeling it `Card Payment` or `Internal Transfer` and setting `status` to `'BSA Review Logged'` if `amount >= 10000` (or `'Completed'` otherwise).
4. **Accessible User Feedback:**
   * Updates `feedbackType` (`'success'` or `'error'`) and `feedbackMessage`, which renders inside an `aria` live alert (`role="alert"`) for immediate screen-reader and visual confirmation.

---

### 2. Companion C# / .NET Microservice (`backend-api/Controllers/AccountsController.cs`)

The backend controller demonstrates how an Alkami ORB / credit union microservice structures its REST endpoints and Data Transfer Objects (DTOs) to match the Vue frontend:

* **`GET /api/v1/accounts/{memberId}` (`GetMemberAccounts`)**: Returns a structured JSON payload containing `MemberId` and the member's `Accounts` collection.
* **`POST /api/v1/accounts/transfer` (`ExecuteInternalTransfer`)**: Accepts a `TransferRequest(string FromAccountId, string ToAccountId, decimal Amount)` record, validates that `Amount > 0`, logs a structured `ILogger` compliance event when `Amount >= 10000m`, and returns a receipt containing a `TransactionId` (`Guid`), `Status`, and `TimestampUtc`.

---

## Local Development

### Run the Vue Frontend
```bash
cd frontend
npm install
npm run dev
```

### Run the C# / .NET API
```bash
cd backend-api
dotnet run
```
