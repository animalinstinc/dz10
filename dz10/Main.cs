using System;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        AccountFactory factory = new AccountFactory();

        int n1 = factory.CreateAccount(1500m);
        int n2 = factory.CreateAccount(2345m, AccountType.Current);
        int n3 = factory.CreateAccount(42132m, AccountType.Savings);
        int n4 = factory.CreateAccount();
        int n5 = factory.CreateAccount(AccountType.Savings);

        BankAccount first = factory.GetAccount(n1);
        BankAccount second = factory.GetAccount(n2);
        BankAccount third = factory.GetAccount(n3);
        BankAccount fourth = factory.GetAccount(n4);
        BankAccount fifth = factory.GetAccount(n5);
        first.Deposit(1000m);
        second.Withdraw(324m);
        third.Deposit(4325m);
        second.Transfer(first, 324m);
        first.Transfer(third, 4135m);
        third.Transfer(second, 1m);
        first.Print();
        second.Print();
        third.Print();
        fourth.Print();
        fifth.Print();
        first.PrintTransactions();
        second.PrintTransactions();
        third.PrintTransactions();
        first.Dispose();
        second.Dispose();
        third.Dispose();
        factory.CloseAccount(n4);
        factory.CloseAccount(n5);
        BankAccount a = factory.GetAccount(factory.CreateAccount(1000m, AccountType.Savings));
        BankAccount b = factory.GetAccount(factory.CreateAccount(1000m, AccountType.Savings));
        BankAccount c = factory.GetAccount(factory.CreateAccount(500m, AccountType.Current));

        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);
        Console.WriteLine();

        Console.WriteLine("a == b: " + (a == b));
        Console.WriteLine("a != b: " + (a != b));
        Console.WriteLine("a == c: " + (a == c));
        Console.WriteLine("a != c: " + (a != c));
        Console.WriteLine("a.Equals(b): " + a.Equals(b));
        Console.WriteLine("a.Equals(c): " + a.Equals(c));
        Console.WriteLine("a.Equals(null): " + a.Equals(null));
        Console.WriteLine("Хеш a: " + a.GetHashCode());
        Console.WriteLine("Хеш b: " + b.GetHashCode());
    }
}