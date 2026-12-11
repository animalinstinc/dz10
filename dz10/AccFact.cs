using System;
using System.Collections;
class AccountFactory
{
    private Hashtable accounts = new Hashtable();

    public int CreateAccount()
    {
        BankAccount acc = new BankAccount();
        accounts.Add(acc.GetAccountNumber(), acc);
        return acc.GetAccountNumber();
    }
    public int CreateAccount(decimal balance)
    {
        BankAccount acc = new BankAccount(balance);
        accounts.Add(acc.GetAccountNumber(), acc);
        return acc.GetAccountNumber();
    }
    public int CreateAccount(AccountType type)
    {
        BankAccount acc = new BankAccount(type);
        accounts.Add(acc.GetAccountNumber(), acc);
        return acc.GetAccountNumber();
    }
    public int CreateAccount(decimal balance, AccountType type)
    {
        BankAccount acc = new BankAccount(balance, type);
        accounts.Add(acc.GetAccountNumber(), acc);
        return acc.GetAccountNumber();
    }
    public BankAccount GetAccount(int number)
    {
        return (BankAccount)accounts[number];
    }
    public void CloseAccount(int number)
    {
        accounts.Remove(number);
    }
}