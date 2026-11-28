namespace BlazorBank.Models;

public class SavingsAccount : BankAccount
{
    public SavingsAccount(string accNo, Customer customer, double opening)
        : base(accNo, customer, opening) { }

    public override string AccountType => "Savings Account";
    public override double InterestRate => 4.0;
    public override double MinimumBalance => 500;

    public override string AccountPolicy() =>
        "Interest 4% per year (simple). Minimum balance ₹500. Up to 5 free withdrawals per month.";
}
