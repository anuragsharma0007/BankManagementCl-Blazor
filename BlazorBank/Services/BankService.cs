using BlazorBank.Models;

namespace BlazorBank.Services;

public class BankService
{
    public static readonly string[] AccountTypes = { "Savings", "Current", "Fixed Deposit" };

    private readonly List<BankAccount> accounts = new();
    private int nextAccountNo = 1001;
    private int nextCustomerId = 1;

    public BankService()
    {
        // Sample data so the app is not empty on first run
        CreateAccount("Rahul Sharma", "rahul@example.com", "9876543210", "12 MG Road, Dehradun", "Savings", 25000);
        CreateAccount("Priya Verma", "priya@example.com", "9123456780", "45 Park Street, Noida", "Current", 60000);
        CreateAccount("Amit Singh", "amit@example.com", "9988776655", "8 Civil Lines, Lucknow", "Fixed Deposit", 100000);
    }

    public IReadOnlyList<BankAccount> GetAll() => accounts.AsReadOnly();

    public BankAccount Find(string accountNumber)
    {
        return accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
    }

    public double TotalBalance => accounts.Sum(a => a.Balance);

    public (BankAccount Account, string Error) CreateAccount(
        string name, string email, string phone, string address, string type, double opening)
    {
        if (string.IsNullOrWhiteSpace(name)) return (null, "Customer name is required.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) return (null, "Enter a valid email address.");
        if (phone == null || phone.Length != 10 || !phone.All(char.IsDigit)) return (null, "Phone number must be 10 digits.");
        if (string.IsNullOrWhiteSpace(address)) return (null, "Address is required.");

        var customer = new Customer
        {
            Id = nextCustomerId,
            Name = name.Trim(),
            Email = email.Trim(),
            Phone = phone,
            Address = address.Trim()
        };

        string accNo = "ACC" + nextAccountNo;

        // Parent reference pointing to a child object
        BankAccount account = type switch
        {
            "Savings" => new SavingsAccount(accNo, customer, opening),
            "Current" => new CurrentAccount(accNo, customer, opening),
            "Fixed Deposit" => new FixedDepositAccount(accNo, customer, opening),
            _ => null
        };

        if (account == null) return (null, "Select a valid account type.");
        if (opening < account.MinimumBalance)
            return (null, "Opening deposit must be at least " + Fmt.Money(account.MinimumBalance) + " for a " + account.AccountType + ".");

        nextAccountNo++;
        nextCustomerId++;
        accounts.Add(account);
        return (account, null);
    }
}
