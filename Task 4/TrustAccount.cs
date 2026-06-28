using System;

public class TrustAccount : SavingsAccount
{
    private int withdrawCount;

    public TrustAccount(string name = "Unnamed Trust Account",
                        double balance = 0.0,
                        double interestRate = 5.0)
        : base(name, balance, interestRate)
    {
        withdrawCount = 0;
    }

    public override bool Deposit(double amount)
    {
        bool success = base.Deposit(amount);

        if (success && amount >= 5000)
        {
            Balance += 50;
        }

        return success;
    }

    public override bool Withdraw(double amount)
    {
        if (withdrawCount >= 3)
        {
            return false;
        }

        if (amount > Balance * 0.20)
        {
            return false;
        }

        bool success = base.Withdraw(amount);

        if (success)
        {
            withdrawCount++;
        }

        return success;
    }

    public override string ToString()
    {
        return $"[Trust Account: {Name}: {Balance}: {InterestRate}%]";
    }
}
