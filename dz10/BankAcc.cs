using System;
using System.Collections;
using System.IO;

enum AccountType { Current, Savings }

class BankTransaction
{
    public readonly DateTime Date;
    public readonly decimal Amount;

    public BankTransaction(decimal amount)
    {
        Date = DateTime.Now;
        Amount = amount;
    }
}
class BankAccount : IDisposable
{
    private static int lastNumber = 0;
    private int accountNumber;
    private decimal balance;
    private AccountType accountType;
    private Queue transactions = new Queue();
    public void Dispose()
    {
        using (StreamWriter writer = new StreamWriter($"account_{accountNumber}.txt"))
        {
            foreach (BankTransaction t in transactions)
                writer.WriteLine($"{t.Date}: {t.Amount}");
        }
        GC.SuppressFinalize(this);
    }
    internal BankAccount()
    {
        accountNumber = GenerateNumber();
        balance = 0;
        accountType = AccountType.Current;
    }
    internal BankAccount(decimal balance)
    {
        accountNumber = GenerateNumber();
        this.balance = balance;
        accountType = AccountType.Current;
    }
    internal BankAccount(AccountType accountType)
    {
        accountNumber = GenerateNumber();
        balance = 0;
        this.accountType = accountType;
    }
    internal BankAccount(decimal balance, AccountType accountType)
    {
        accountNumber = GenerateNumber();
        this.balance = balance;
        this.accountType = accountType;
    }
    private static int GenerateNumber()
    {
        lastNumber++;
        return lastNumber;
    }
    public int GetAccountNumber()
    {
        return accountNumber;
    }
    public decimal GetBalance()
    {
        return balance;
    }
    public AccountType GetAccountType()
    {
        return accountType;
    }
    public void Print()
    {
        Console.WriteLine($"Номер счёта: {accountNumber}");
        Console.WriteLine($"Баланс: {balance}");
        Console.WriteLine($"Тип счёта: {accountType}");
        Console.WriteLine();
    }

    public void PrintTransactions()
    {
        foreach (BankTransaction t in transactions)
            Console.WriteLine($"{t.Date}: {t.Amount}");
        Console.WriteLine();
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть больше нуля");
            return;
        }
        balance += amount;
        transactions.Enqueue(new BankTransaction(amount));
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
        {
            Console.WriteLine("Недостаточно средств или введена неверная сумма");
            return false;
        }
        balance -= amount;
        transactions.Enqueue(new BankTransaction(-amount));
        return true;
    }

    public bool Transfer(BankAccount source, decimal amount)
    {
        if (source.Withdraw(amount))
        {
            Deposit(amount);
            return true;
        }
        return false;
    }
}