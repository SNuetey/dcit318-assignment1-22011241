using System;

class TicketPriceCalculator
{
    static void Main()
    {
        Console.WriteLine(" Welcome to the Movie Theater Ticket System!");
        Console.WriteLine("Regular Ticket: GHC10 | Discounted (Age ≤ 12 or ≥ 65): GHC7\n");

        while (true)
        {
            int age = GetValidAge();

            decimal price = CalculateTicketPrice(age);
            Console.WriteLine($" Age: {age} → Ticket Price: GHC{price}\n");

            Console.Write("Would you like to check another ticket? (Y/N): ");
            string response = Console.ReadLine().Trim().ToLower();

            if (response != "y" && response != "yes")
            {
                Console.WriteLine("\nThank you for using the system. Enjoy your movie! 🍿");
                break;
            }

            Console.WriteLine("--------------------------------------------\n");
        }
    }

    
    static int GetValidAge()
    {
        int age;
        while (true)
        {
            Console.Write("Please enter your age: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out age) && age >= 0 && age <= 120)
            {
                return age;
            }
            else
            {
                Console.WriteLine(" Invalid input. Please enter a valid age between 0 and 120.");
            }
        }
    }

    // Method to calculate the ticket price
    static decimal CalculateTicketPrice(int age)
    {
        if (age <= 12 || age >= 65)
        {
            return 7.00m; // Discounted price
        }
        else
        {
            return 10.00m; // Regular price
        }
    }
}
