# 🏦 BlazorBank – Banking Management System

A simple banking management web app built with **Blazor (Interactive Server)** and **C# on .NET 10**. It lets you create bank accounts, view customer details, deposit and withdraw money, calculate interest, and read the bank's policies. The project is also a clean demonstration of **Object-Oriented Programming** concepts in C# (abstraction, inheritance, polymorphism, encapsulation).

---

## 👨‍💻 Developer

**Anurag Sharma**
Final Year B.Tech CSE, Galgotias University

## 🎯 Purpose

This project was developed to learn ASP.NET Core Blazor, C# OOP concepts, and web application development while implementing a real-world banking management system.

## 🔗 Repository

https://github.com/anuragsharma0007/BankManagementCl-Blazor


## ✨ Features

- **Dashboard** – total number of accounts and total balance across the bank
- **Accounts** – list of all accounts with account number, customer, type and balance
- **Account Details** – full customer details, balance, minimum balance, service charge and opening date
- **Create Account** – open a Savings, Current or Fixed Deposit account with input validation
- **Deposit / Withdraw** – with minimum-balance rules enforced on withdrawals
- **Interest Calculator** – interest for any account over any number of years, plus a year-wise (1–5 years) table
- **Banking Policy** – general bank rules and the rules of each account type
- Amounts shown in Indian Rupees (₹) using the `en-IN` format

---

## 🧾 Account Types

| Account Type | Interest Rate | Interest Type | Minimum Balance |
|---|---|---|---|
| Savings Account | 4% per year | Simple interest | ₹500 |
| Current Account | None | No interest | ₹5,000 |
| Fixed Deposit | 6.5% per year | Compound interest (yearly) | ₹10,000 |

A service charge of ₹100 applies if the balance falls below the account's minimum balance. Withdrawals that would break the minimum balance rule are rejected.

---

## 🧠 OOP Concepts Used

All the OOP logic lives in the `Models` folder:

- **Abstraction** – `BankAccount` is an abstract parent class holding the common rules
- **Inheritance** – `SavingsAccount`, `CurrentAccount` and `FixedDepositAccount` inherit from `BankAccount`
- **Polymorphism** – child classes `override` `InterestRate`, `MinimumBalance`, `InterestType` and `AccountPolicy()`; `FixedDepositAccount` also overrides `CalculateInterest()` to use compound interest. A parent-type reference (`BankAccount`) holds child objects.
- **Encapsulation** – `Balance` has a `private set`, so it can only change through `Deposit()` and `Withdraw()`
- **Static method** – `BankAccount.BankPolicy()` returns the general rules of the bank
- **Private method** – `CalculateServiceCharge()` is used only inside `BankAccount`
- **Non-virtual property** – `AccountNumber` has no setter and is not virtual, so it can't be changed or overridden

---

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Blazor Web App (Interactive Server render mode)
- **Target framework:** .NET 10 (`net10.0`)
- **Styling:** plain CSS (`wwwroot/app.css`)
- **Storage:** in-memory (no database)

---

## 📁 Project Structure

```
BlazorBank/
├── Components/
│   ├── Layout/
│   │   └── MainLayout.razor        # Top bar and navigation
│   ├── Pages/
│   │   ├── Home.razor              # Dashboard
│   │   ├── Accounts.razor          # All accounts
│   │   ├── AccountDetails.razor    # Customer + account details, deposit/withdraw
│   │   ├── CreateAccount.razor     # New account form
│   │   ├── Interest.razor          # Interest calculator
│   │   └── Policy.razor            # Banking policy
│   ├── App.razor
│   └── Routes.razor
├── Models/
│   ├── BankAccount.cs              # Abstract parent class
│   ├── SavingsAccount.cs
│   ├── CurrentAccount.cs
│   ├── FixedDepositAccount.cs
│   └── Customer.cs
├── Services/
│   └── BankService.cs              # In-memory bank (singleton service)
├── wwwroot/
│   └── app.css
├── Fmt.cs                          # Currency formatting helper
├── Program.cs
└── BlazorBank.csproj
```

---

## 📷 Screenshots

### Dashboard
![Dashboard](BlazorBank/Screenshots/Dashboard.png.png)

### Accounts Page
![Accounts Page](BlazorBank/Screenshots/AllAcc.png.png)

### Create Account Page
![Create Account Page](BlazorBank/Screenshots/CreateAcc.png.png)

### Interest Calculator
![Interest Calculator](BlazorBank/Screenshots/interest.png.png)

### Banking Policy
![Banking Policy](BlazorBank/Screenshots/BankingPolicy.png.png)

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (if you use another SDK, change `net10.0` in `BlazorBank.csproj`)
- Visual Studio 2022 or later, or any terminal

### Run in Visual Studio

1. Clone or download the repository
2. Open `BlazorBank.csproj` using **File > Open > Project/Solution**
3. Press **F5**

### Run from the terminal

```bash
git clone https://github.com/anuragsharma0007/BankManagementCl-Blazor.git
cd BankManagementCl-Blazor/BlazorBank
dotnet restore
dotnet run
```

Then open the URL printed in the terminal. With the default launch profile it is:

- https://localhost:7100
- http://localhost:5100

---

## 📌 Notes

- Data is stored **in memory only** and resets every time the app restarts.
- Three sample accounts are created on startup (Savings, Current and Fixed Deposit) so the app is not empty on first run.
- Account numbers start from `ACC1001`.

### Validation rules when creating an account

- Name and address are required
- Email must be valid (contain `@`)
- Phone number must be exactly 10 digits
- Opening deposit must be at least the minimum balance of the chosen account type

---

## 💼 Skills Demonstrated

- Object-Oriented Programming
- ASP.NET Core Blazor
- C#
- Dependency Injection
- Form Validation
- Interactive Web UI
- Banking Domain Concepts

---

## 🔮 Future Improvements

- Save data in a real database (e.g. SQL Server with Entity Framework Core)
- User login and authentication
- Transaction history for each account
- Transfers between accounts

---

## 📄 License

This project is for learning purposes. Add a license of your choice (e.g. MIT) before publishing.
