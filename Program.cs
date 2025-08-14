using System;
using System.Collections.Generic;

class FinanceApp
{
    private List<Transaction> _transactions = new List<Transaction>();

    public void Run()
    {
        // i. Instantiate a SavingsAccount
        SavingsAccount account = new SavingsAccount("SA-001", 1000m);

        // ii. Create three Transaction records
        Transaction t1 = new Transaction(1, DateTime.Now, 150.00m, "Groceries");
        Transaction t2 = new Transaction(2, DateTime.Now, 200.00m, "Utilities");
        Transaction t3 = new Transaction(3, DateTime.Now, 75.00m, "Entertainment");

        // iii. Process each transaction with the appropriate processor
        ITransactionProcessor mobileMoney = new MobileMoneyProcessor();
        ITransactionProcessor bankTransfer = new BankTransferProcessor();
        ITransactionProcessor cryptoWallet = new CryptoWalletProcessor();

        mobileMoney.Process(t1);
        bankTransfer.Process(t2);
        cryptoWallet.Process(t3);

        // iv. Apply each transaction to the SavingsAccount
        account.ApplyTransaction(t1);
        account.ApplyTransaction(t2);
        account.ApplyTransaction(t3);

        // v. Add all transactions to _transactions
        _transactions.Add(t1);
        _transactions.Add(t2);
        _transactions.Add(t3);

        Console.WriteLine("All transactions processed and applied.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        FinanceApp app = new FinanceApp();
        app.Run();
    }
}