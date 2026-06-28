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
        double depositAmount = amount;

        if (depositAmount >= 5000)
        {
            depositAmount += 50;
        }

        return base.Deposit(depositAmount);
    }

    public override bool Withdraw(double amount)
    {
        if (withdrawCount >= 3)
        {
            return false;
        }

        if (amount > Balance * 0.2)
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