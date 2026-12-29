<img src="frontend/public/TTCU.webp" alt="TTCU Federal Credit Union" height="54" />

# TTCU Digital Banking Widget (Vue 3 & C#/.NET Demo)

[![Live Demo](https://shields.io/badge/Live_Demo-Launch_Widget-006747?style=for-the-badge&logo=netlify&logoColor=white)](https://vue-banking-widget.netlify.app)

A modular, WCAG-accessible **Account Summary, Transfers & Payments, and Recent Activity** widget built with **Vue 3 (Composition API)**, **TypeScript**, and a companion **C# / .NET Web API** backend.

---

## Widget Preview

### Account Summary & Branded Header
![TTCU Digital Banking Account Summary](docs/images/AccountOverview.png?v=2)

### Transfers & Payments
![Transfers and Payments Form](docs/images/QuickTransferCardPayment.png?v=2)

### Recent Activity
![Recent Activity Ledger](docs/images/RecentActivity.png?v=2)

---

## What It Does

* **Branded Header & Tulsa Language Support:** Displays the TTCU Federal Credit Union logo badge, member greeting (`Kaylene Hess`, `•••• 4821`), live **Available Balance** (`$71,695.50`), and a Google Translate selector scoped to Tulsa's top spoken languages (**English, Spanish, Vietnamese, and Hmong**).
* **3-Row Account Summary Grid:** Organizes 7 accounts into clear rows—**Checking** (2 accounts), **Savings** (2 accounts), and **Loans & Credit Cards** (`TTCU Auto Loan` at `3.00% APR`, `TTCU Visa Platinum` at `14.99% APR`, and `TTCU Visa CashBack` at `17.49% APR`)—with hover and keyboard-focusable (`tabindex="0"`) APY/APR tooltips.
* **Smart Transfer & Payment Logic:** Restricts funding sources to deposit accounts, prevents overdrafts or loan/card overpayments, and automatically applies transfers as additions (deposit-to-deposit) or principal/balance reductions (loan and card payments).
* **BSA Compliance & Live Activity Ledger:** Flags transfers of **\$10,000+** with a live `role="status"` notice before submission, tags the entry as `BSA Review Logged`, and prepends every transaction to **Recent Activity**.

---

## How It's Built & Styled

* **Frontend (`frontend/src/components/MemberAccountWidget.vue`):** Built as a self-contained Vue 3 Single-File Component using `<script setup>`, reactive `ref()` state, and `computed()` properties (`checkingAccounts`, `savingsAccounts`, `loanAndCreditAccounts`, `totalBalance`, and `isBsaFlagged`). Styled with `<style scoped>`, CSS Grid/Flexbox responsive layouts, and TTCU brand tokens (`#006747` Emerald Green and `#003b49` Deep Navy-Teal).
* **Companion C# / .NET API (`backend-api/`):**
  * `AccountsController.cs`: Exposes `GET /api/v1/accounts/{memberId}` and `POST /api/v1/accounts/transfer` with DTO validation and structured `ILogger` BSA compliance logging.
  * `AuthController.cs` & `authService.js`: Models host-injected 15-minute OAuth2 / JWT Bearer session validation and `member_id` claim checks to prevent cross-member access.

---

## Repository Structure

```text
Vue-Banking-Widget/
├── docs/images/                      # Preview screenshots
├── frontend/
│   ├── index.html                    # Mount target & Tulsa Google Translate loader
│   ├── public/TTCU.webp              # TTCU brand logo asset
│   └── src/
│       ├── main.ts                   # Vue 3 application entry point
│       ├── App.vue                   # Host shell mounting the widget
│       ├── components/
│       │   └── MemberAccountWidget.vue
│       └── services/
│           └── authService.js        # OAuth2 / JWT session & header helper
└── backend-api/
    ├── Program.cs                    # .NET 10 Web API startup
    ├── BankingWidgetApi.http         # REST test requests
    └── Controllers/
        ├── AccountsController.cs     # Accounts & transfer/payment endpoints
        └── AuthController.cs         # JWT session & member claim verification
```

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
