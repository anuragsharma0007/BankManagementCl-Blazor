# BlazorBank - Banking Management System (Blazor Web App)

Features: Dashboard, Accounts (balance + account type), Customer details, Create Account,
Interest calculator, Banking Policy, Deposit / Withdraw.

## Run in Visual Studio
1. Extract the ZIP.
2. In Visual Studio: File > Open > Project/Solution, select `BlazorBank.csproj`.
3. Press F5.

## Run from terminal
```bash
dotnet restore
dotnet run
```
Open the localhost URL printed in the terminal.

## Notes
- Target framework: .NET 10 (change `net10.0` in `BlazorBank.csproj` if you use another SDK).
- Data is kept in memory and resets when the app restarts. 3 sample accounts are created at start.
- OOP used in `Models`: abstract `BankAccount` with `SavingsAccount`, `CurrentAccount`, `FixedDepositAccount`
  (virtual/override, static method, private method, non-virtual property).
