public class BankAccount
{
    private string accountNumber;
    private double balance;

    public BankAccount(String accountNUmber, double balance)
    {
        this.accountNumber = accountNUmber;
        Balance = balance;
    }

    public string AccountNumber
    {
        get
        {
            return accountNumber;
        }
    }

     public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance must be greater than 0.");
            }
        }

    }
    public void Deposit(double amount)
    {       
        if(amount > 0)
        {
            balance += amount;
            Console.Write("Deposited");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("cant deposite ");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful");
        }
        else
        {
            Console.WriteLine("Invalid or insufficient balance");
        }
    }
}




