using System;

public class CheckingAccount : Account
{
    private const double fee = 1.50;

    public CheckingAccount(string name = "Unnamed Checking Account", double balance = 0.0)
        : base(name, balance)
    {
    }

    public override bool Withdraw(double amount)
    {
        double totalAmount = amount + fee;
        return base.Withdraw(totalAmount);
    }

    public override string ToString()
    {
        return $"[Checking Account: {Name}: {Balance}]";
    }
}