namespace BlazorBank.Models;

// Parent class (abstract): common rules for every account
public abstract class BankAccount
{
    // No setter and not virtual: cannot be changed or overridden ("final")
    public string AccountNumber { get; }
    public Customer Customer { get; }
    public double Balance { get; private set; }
    public DateTime OpenedOn { get; }

    protected BankAccount(string accountNumber, Customer customer, double openingBalance)
    {
        AccountNumber = accountNumber;
        Customer = customer;
        Balance = openingBalance;
        OpenedOn = DateTime.Now;
    }

    // Each child class gives its own values (polymorphism)
    public abstract string AccountType { get; }
    public virtual double InterestRate => 0;
    public virtual double MinimumBalance => 500;
    public virtual string InterestType => "Simple interest";
    public virtual string AccountPolicy() => "Standard account rules apply.";

    // Instance method: child classes may override it
    public virtual double CalculateInterest(int years)
    {
        return Balance * InterestRate * years / 100.0;
    }

    // Static method: general rules of the bank
    public static string[] BankPolicy()
    {
        return new[]
        {
            "KYC (identity and address proof) is mandatory for every customer.",
            "Each account type has a minimum balance that must be maintained.",
            "A service charge of ₹100 applies if the balance falls below the minimum.",
            "Interest is calculated on the current balance, as per the account type.",
            "Withdrawals that break the minimum balance rule are not allowed.",
            "Customers must report lost cards or suspicious activity immediately."
        };
    }

    // Private method: used only inside this class
    private double CalculateServiceCharge()
    {
        return Balance < MinimumBalance ? 100 : 0;
    }

    public double ServiceCharge => CalculateServiceCharge();

    public string Deposit(double amount)
    {
        if (amount <= 0) return "Amount must be greater than 0.";
        Balance += amount;
        return null;
    }

    public string Withdraw(double amount)
    {
        if (amount <= 0) return "Amount must be greater than 0.";
        if (Balance - amount < MinimumBalance)
            return "Withdrawal not allowed. Minimum balance of " + Fmt.Money(MinimumBalance) + " must remain.";
        Balance -= amount;
        return null;
    }
}
