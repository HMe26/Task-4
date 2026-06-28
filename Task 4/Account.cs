using System;

public class Account
{
    public string Name { get; set; }
    public double Balance { get; protected set; }

    public Account(string name = "Unnamed Account", double balance = 0.0)
    {
        Name = name;
        Balance = balance;
    }

    public virtual bool Deposit(double amount)
    {
        if (amount < 0)
        {
            return false;
        }

        Balance += amount;
        return true;
    }

    public virtual bool Withdraw(double amount)
    {
        bool success = false;

        if (Balance >= amount)
        {
            Balance -= amount;
            success = true;
        }

        return success;
    }

    public override string ToString()
    {
        return $"[Account: {Name}: {Balance}]";
    }
}