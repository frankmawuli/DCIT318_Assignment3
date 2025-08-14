public record Transaction(
    int Id,
    DateTime Date,
    decimal Amount,
    string Category
);
public interface ITransactionProcessor
{
    void Process(Transaction transaction);
}



class BankTransferProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        // Logic to process bank transfer transactions
        Console.WriteLine($"Processing Bank Transfer: Amount: {transaction.Amount}, Date: {transaction.Date}, Category: {transaction.Category}");
    }
}

class MobileMoneyProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        // Logic to process mobile money transactions
        Console.WriteLine($"Processing Mobile Money: Amount: {transaction.Amount}, Date: {transaction.Date}, Category: {transaction.Category}");
    }
}


class CryptoWalletProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Processing Cryptocurrency: Amount: {transaction.Amount}, Date: {transaction.Date}, Category: {transaction.Category}");
    }
}





class Account
{
    string AccountNumber;
    protected decimal Balance;

    public Account(string accountNumber, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        Balance = initialBalance;
    }


    public virtual void ApplyTransaction(Transaction transaction)
    {
        Balance -= transaction.Amount;
    }
}


class SavingsAccount : Account
{
    public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance)
    {
    }

    public override void ApplyTransaction(Transaction transaction)
    {
        if (transaction.Amount > Balance)
        {
            Console.WriteLine("Insufficient funds for this transaction.");
        }
        else
        {
            Balance -= transaction.Amount;
            Console.WriteLine($"Savings Account Transaction: Amount: {transaction.Amount}, New Balance: {Balance}");
        }
    }

}




