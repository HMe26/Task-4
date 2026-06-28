using System;
using System.Collections.Generic;

public static class AccountUtil
{
    public static void Display(List<Account> accounts)
    {
        Console.WriteLine("\n========== Accounts ==========");

        foreach (Account acc in accounts)
        {
            Console.WriteLine(acc);
        }
    }

    public static void Deposit(List<Account> accounts, double amount)
    {
        Console.WriteLine("\n========== Deposit ==========");

        foreach (Account acc in accounts)
        {
            bool success = acc.Deposit(amount);

            if (success)
                Console.WriteLine($"Deposited {amount} into {acc}");
            else
                Console.WriteLine($"Could not deposit {amount} into {acc}");
        }
    }

    public static void Withdraw(List<Account> accounts, double amount)
    {
        Console.WriteLine("\n========== Withdraw ==========");

        foreach (Account acc in accounts)
        {
            bool success = acc.Withdraw(amount);

            if (success)
                Console.WriteLine($"Withdrew {amount} from {acc}");
            else
                Console.WriteLine($"Could not withdraw {amount} from {acc}");
        }
    }

    public static void Display(List<SavingsAccount> accounts)
    {
        Console.WriteLine("\n========== Savings Accounts ==========");

        foreach (SavingsAccount acc in accounts)
        {
            Console.WriteLine(acc);
        }
    }

    public static void Deposit(List<SavingsAccount> accounts, double amount)
    {
        Console.WriteLine("\n========== Deposit ==========");

        foreach (SavingsAccount acc in accounts)
        {
            bool success = acc.Deposit(amount);

            if (success)
                Console.WriteLine($"Deposited {amount} into {acc}");
            else
                Console.WriteLine($"Could not deposit {amount} into {acc}");
        }
    }

    public static void Withdraw(List<SavingsAccount> accounts, double amount)
    {
        Console.WriteLine("\n========== Withdraw ==========");

        foreach (SavingsAccount acc in accounts)
        {
            bool success = acc.Withdraw(amount);

            if (success)
                Console.WriteLine($"Withdrew {amount} from {acc}");
            else
                Console.WriteLine($"Could not withdraw {amount} from {acc}");
        }
    }

    public static void Display(List<CheckingAccount> accounts)
    {
        Console.WriteLine("\n========== Checking Accounts ==========");

        foreach (CheckingAccount acc in accounts)
        {
            Console.WriteLine(acc);
        }
    }

    public static void Deposit(List<CheckingAccount> accounts, double amount)
    {
        Console.WriteLine("\n========== Deposit ==========");

        foreach (CheckingAccount acc in accounts)
        {
            bool success = acc.Deposit(amount);

            if (success)
                Console.WriteLine($"Deposited {amount} into {acc}");
            else
                Console.WriteLine($"Could not deposit {amount} into {acc}");
        }
    }

    public static void Withdraw(List<CheckingAccount> accounts, double amount)
    {
        Console.WriteLine("\n========== Withdraw ==========");

        foreach (CheckingAccount acc in accounts)
        {
            bool success = acc.Withdraw(amount);

            if (success)
                Console.WriteLine($"Withdrew {amount} from {acc}");
            else
                Console.WriteLine($"Could not withdraw {amount} from {acc}");
        }
    }

    public static void Display(List<TrustAccount> accounts)
    {
        Console.WriteLine("\n========== Trust Accounts ==========");

        foreach (TrustAccount acc in accounts)
        {
            Console.WriteLine(acc);
        }
    }

    public static void Deposit(List<TrustAccount> accounts, double amount)
    {
        Console.WriteLine("\n========== Deposit ==========");

        foreach (TrustAccount acc in accounts)
        {
            bool success = acc.Deposit(amount);

            if (success)
                Console.WriteLine($"Deposited {amount} into {acc}");
            else
                Console.WriteLine($"Could not deposit {amount} into {acc}");
        }
    }

    public static void Withdraw(List<TrustAccount> accounts, double amount)
    {
        Console.WriteLine("\n========== Withdraw ==========");

        foreach (TrustAccount acc in accounts)
        {
            bool success = acc.Withdraw(amount);

            if (success)
                Console.WriteLine($"Withdrew {amount} from {acc}");
            else
                Console.WriteLine($"Could not withdraw {amount} from {acc}");
        }
    }
}