using System;

class Search2
{
    static void CheckVowels(string text)
    {
        string vowels = "aeiouAEIOU";
        bool found = false;

        foreach (char ch in text)
        {
            for (int i = 0; i < vowels.Length; i++)
            {
                if (ch == vowels[i])
                {
                    found = true;
                    break;
                }
            }

            if (found)
            {
                break;
            }
        }

        if (found)
        {
            Console.WriteLine("The string contains vowels.");
        }
        else
        {
            throw new ArgumentException("The string does not contain any vowels.");
        }
    }

    static void Main()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        try
        {
            CheckVowels(input);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}