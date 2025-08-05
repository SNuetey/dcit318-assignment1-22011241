using System;

class TriangleTypeIdentifier
{
    static void Main()
    {
        Console.WriteLine("🔺 Triangle Type Identifier 🔺\n");

        while (true)
        {
            // Prompt and validate input
            double a = GetValidSide("Enter length of side A: ");
            double b = GetValidSide("Enter length of side B: ");
            double c = GetValidSide("Enter length of side C: ");

            Console.WriteLine();

            // Check triangle validity using the Triangle Inequality Theorem
            if (IsValidTriangle(a, b, c))
            {
                string triangleType = DetermineTriangleType(a, b, c);
                Console.WriteLine($" The triangle is **{triangleType}**.\n");
            }
            else
            {
                Console.WriteLine(" The given sides do NOT form a valid triangle.\n");
            }

            Console.Write("Would you like to check another triangle? (Y/N): ");
            string answer = Console.ReadLine().Trim().ToLower();
            if (answer != "y" && answer != "yes")
            {
                Console.WriteLine("\nThank you for using the Triangle Type Identifier. Goodbye! 🧮");
                break;
            }

            Console.WriteLine("\n---------------------------------------------\n");
        }
    }

    // Get a valid side from user
    static double GetValidSide(string prompt)
    {
        double side;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (double.TryParse(input, out side) && side > 0)
            {
                return side;
            }
            else
            {
                Console.WriteLine(" Invalid input. Please enter a positive number.");
            }
        }
    }

    // Check if the sides form a valid triangle
    static bool IsValidTriangle(double a, double b, double c)
    {
        return (a + b > c) && (a + c > b) && (b + c > a);
    }

    // Determine triangle type
    static string DetermineTriangleType(double a, double b, double c)
    {
        if (a == b && b == c)
            return "Equilateral";
        else if (a == b || b == c || a == c)
            return "Isosceles";
        else
            return "Scalene";
    }
}
