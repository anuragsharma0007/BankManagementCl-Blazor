namespace BlazorBank.Models;

public class CurrentAccount : BankAccount
{
    public CurrentAccount(string accNo, Customer customer, double opening)
        : base(accNo, customer, opening) { }

    public override string AccountType => "Current Account";
    public override double InterestRate => 0;
    public override double MinimumBalance => 5000;
    public override string InterestType => "No interest";

    public override string AccountPolicy() =>
        "No interest is paid. Minimum balance ₹5,000. Made for businesses with unlimited transactions.";
}
