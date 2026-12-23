# TTCU Digital Banking Widget (Vue 3 & C#/.NET Microservice Demo)

A modular, WCAG-accessible **Account Overview, Quick Transfer, & Card Payment** widget built with **Vue 3 (Composition API)**, **Alkami Iris UI design tokens**, and a companion **C# / .NET Web API** controller.

---

## Widget Preview

### Account Overview & Nicknamed Shares
![TTCU Digital Banking Account Overview](docs/images/AccountOverview.png)

### Quick Transfer & Card Payment
![Quick Transfer and Card Payment Form](docs/images/QuickTransferCardPayment.png)

### Recent Activity Feed
![Recent Activity Ledger](docs/images/RecentActivity.png)

---

## Key Capabilities

* **Multi-Account Portfolio Summary:** Displays **5 deposit accounts** (`Bills & Expenses (Classic Checking)`, `Entertainment (Free Checking)`, `CC Payoff Fund (Share Savings)`, `TTCU LevelUp Savings`, and `12-Month Share Certificate`) alongside **2 credit card accounts** (`TTCU Visa Platinum` and `TTCU Visa CashBack`).
* **Smart Cash vs. Debt Separation:** Sums only deposit accounts (`type: 'deposit'`) into the **Available Balance** header (`$86,695.50`) so credit card balances do not inflate liquid cash totals.
* **Accessible APY & APR Footnote Tooltips:** Distinguishes dividend-earning deposit rates (**APY**) from carried credit card interest rates (**APR**) using color-coded badges (`#006747` TTCU Green vs. `#003b49` Navy) paired with hover and keyboard-focusable (`tabindex="0"`) `role="tooltip"` explanations.
* **Context-Aware Transfers & Card Payments:**
  * Restricts the **From Deposit Account** selector to deposit accounts only so credit cards cannot be used as funding sources.
  * Automatically switches math and ledger labels depending on the destination: transferring to a deposit account **adds** to the balance (`Internal Transfer`), whereas paying a credit card **subtracts** from the card balance (`Card Payment`) and blocks overpayments.
* **Bank Secrecy Act (BSA) Compliance Flagging:** Dynamically detects transfers of **\$10,000 or more**, displays a live `role="status"` compliance notice before submission, and tags the resulting ledger entry as `BSA Review Logged`.
* **Real-Time Activity Ledger:** Prepends new transfers and card payments to the top of the **Recent Activity** feed with high-contrast TTCU Green merchant titles and formatted currency deltas.

---

## Repository Structure

```text
Vue-Banking-Widget/
├── docs/
│   └── images/
│       ├── account-overview.png                # Account summary & nicknamed shares screenshot
│       ├── quick-transfer.png                  # Transfer & card payment form screenshot
│       └── recent-activity.png                 # Transaction activity ledger screenshot
├── frontend/
│   ├── index.html                              # Loads Alkami Iris foundation & component stylesheets
│   ├── env.d.ts                                # TypeScript module declarations for Vue SFCs
│   └── src/
│       ├── App.vue                             # Host container mounting the banking widget
│       ├── components/
│       │   └── MemberAccountWidget.vue         # Core Vue 3 SFC (state, validation, UI, scoped CSS)
│       └── services/
│           └── authService.js                  # Host-injected OAuth2 / JWT session & header helper
└── backend-api/
    ├── Program.cs                              # ASP.NET Core Web API startup & controller routing
    ├── BankingWidgetApi.http                   # REST client test requests for local verification
    └── Controllers/
        ├── AccountsController.cs               # Member accounts & transfer/card-payment endpoints
        └── AuthController.cs                   # JWT session validation & IDOR claim verification
```

---

## How the Code Works (Architecture & Function Breakdown)

### 1. Frontend Component (`frontend/src/components/MemberAccountWidget.vue`)

#### Props & Reactive State (`<script setup>`)
* **`defineProps`**: Accepts `memberName` (defaulting to `'Andrew Jarrett'`) and `memberNumber` (defaulting to `'•••• 4821'`), allowing the host portal to inject authenticated member context at runtime.
* **`accounts` (`ref`)**: Stores the array of 7 account objects (`id`, `type`, `name`, `number`, `balance`, and `rateLabel`).
* **`transactions` (`ref`)**: Holds the chronological array of local merchant and payroll activity items rendered in the activity panel.

#### Computed Properties (Derived State)
* **`depositAccounts`**: Filters `accounts.value` where `acc.type === 'deposit'` to populate the **From Deposit Account** dropdown.
* **`totalBalance`**: Uses `.reduce()` across `depositAccounts.value` to sum liquid cash balances and formats the result via `toLocaleString('en-US', { style: 'currency', currency: 'USD' })`.
* **`isBsaFlagged`**: Reactively evaluates `Number(transferAmount.value) >= 10000` on every keystroke to toggle the amber BSA audit notice in the UI.

#### Core Transaction Handler (`submitTransfer()`)
When the user submits the transfer form (`@submit.prevent="submitTransfer"`), `submitTransfer()` executes a sequential validation and ledger pipeline:
1. **Input & Rule Validation:** Verifies `amount > 0`, blocks self-transfers (`fromAccount.value === toAccount.value`), checks `amount > source.balance` to prevent overdrafts, and checks `dest.type === 'credit' && amount > dest.balance` to prevent overpaying a credit card balance.
2. **Balance Mutation:** Deducts `amount` from `source.balance`, and either subtracts `amount` from `dest.balance` (for credit card payments) or adds `amount` to `dest.balance` (for deposit transfers).
3. **Ledger & Audit Logging:** Calls `transactions.value.unshift(...)` to insert a new record at the top of the feed, labeling it `Card Payment` or `Internal Transfer` and setting `status` to `'BSA Review Logged'` if `amount >= 10000` (or `'Completed'` otherwise).
4. **Accessible User Feedback:** Updates `feedbackType` (`'success'` or `'error'`) and `feedbackMessage` inside a `role="alert"` banner for immediate visual and screen-reader confirmation.

---

### 2. Companion C# / .NET Microservice (`backend-api/Controllers/AccountsController.cs`)

* **`GET /api/v1/accounts/{memberId}` (`GetMemberAccounts`)**: Returns a structured JSON payload containing `MemberId` and the member's 7 `Accounts` matching the frontend DTOs.
* **`POST /api/v1/accounts/transfer` (`ExecuteInternalTransfer`)**: Accepts a `TransferRequest(string FromAccountId, string ToAccountId, decimal Amount)` record, validates `Amount > 0`, differentiates `Card Payment` (`cc-*`) from `Internal Transfer`, logs a structured `ILogger` compliance event when `Amount >= 10000m`, and returns a receipt with a `TransactionId` (`Guid`), `Status`, and `TimestampUtc`.

---

### 3. Security & Session Architecture (`authService.js` & `AuthController.cs`)

To keep this public portfolio demo immediately testable without a login wall, the live UI runs with pre-hydrated demo data while the repository includes a representative OAuth2 / JWT Bearer security layer:
* **Host-Injected Token Context (`frontend/src/services/authService.js`):** Models how the Alkami ORB container passes a short-lived (15-minute) JWT access token and attaches `Authorization: Bearer` headers to microservice requests.
* **Claim-Scoped Authorization (`backend-api/Controllers/AuthController.cs`):** Uses `[Authorize]` and `ClaimsPrincipal` inspection (`member_id` claim verification) to ensure an authenticated member can only read balances or initiate transfers for their own account IDs.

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
