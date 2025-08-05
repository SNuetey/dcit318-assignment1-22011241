using System;
using System.IO;

class GradeCalculator
{
    static void Main()
    {
        Console.Title = "Advanced Grade Calculator";

        bool continueCalculating = true;
        string filePath = "grades.txt";

        Console.WriteLine("Grade results will be saved to: " + Path.GetFullPath(filePath));

        while (continueCalculating)
        {
            Console.WriteLine("\n=== Grade Calculator ===");

            int grade = GetValidatedGrade();
            char letterGrade = GetLetterGrade(grade);

            Console.WriteLine($"\nNumeric Grade: {grade}");
            Console.WriteLine($"Letter Grade: {letterGrade}");

            SaveToFile(filePath, grade, letterGrade);

            continueCalculating = AskToContinue();
        }

        Console.WriteLine("\nThank you for using the Grade Calculator!");
    }

    static int GetValidatedGrade()
    {
        int grade;
        while (true)
        {
            Console.Write("Enter a grade between 0 and 100: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out grade))
            {
                if (grade >= 0 && grade <= 100)
                    return grade;
                else
                    Console.WriteLine("Error: Grade must be between 0 and 100.\n");
            }
            else
            {
                Console.WriteLine("Error: Invalid input. Please enter a numeric value.\n");
            }
        }
    }

    static char GetLetterGrade(int grade)
    {
        if (grade >= 90)
            return 'A';
        else if (grade >= 80)
            return 'B';
        else if (grade >= 70)
            return 'C';
        else if (grade >= 60)
            return 'D';
        else
            return 'F';
    }

    static bool AskToContinue()
    {
        Console.Write("\nDo you want to enter another grade? (Y/N): ");
        string response = Console.ReadLine().Trim().ToLower();
        return response == "y" || response == "yes";
    }

    static void SaveToFile(string path, int grade, char letter)
    {
        try
        {
            using (StreamWriter sw = new StreamWriter(path, append: true))
            {
                string line = $"{DateTime.Now:G} - Numeric Grade: {grade}, Letter Grade: {letter}";
                sw.WriteLine(line);
            }
            Console.WriteLine(" Result saved to file.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(" Error saving to file: " + ex.Message);
        }
    }
}
