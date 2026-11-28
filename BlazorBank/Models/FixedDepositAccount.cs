namespace BlazorBank.Models;

public class FixedDepositAccount : BankAccount
{
    public FixedDepositAccount(string accNo, Customer customer, double opening)
        : base(accNo, customer, opening) { }

    public override string AccountType => "Fixed Deposit";
    public override double InterestRate => 6.5;
    public override double MinimumBalance => 10000;
    public override string InterestType => "Compound interest (yearly)";

    // Overrides the parent's method: FD uses compound interest
    public override double CalculateInterest(int years)
    {
        return Balance * (Math.Pow(1 + InterestRate / 100.0, years) - 1);
    }

    public override string AccountPolicy() =>
        "Interest 6.5% per year (compounded yearly). Minimum deposit ₹10,000. Premature withdrawal may attract a penalty.";
}
