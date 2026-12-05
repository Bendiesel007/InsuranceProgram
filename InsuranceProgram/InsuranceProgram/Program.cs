using System;

class Program
{
    static void Main()
    {
        // Gather user input
        Console.Write("What is your age?");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Have you ever had a DUI? (true/false: ");
        bool hasDui = bool.Parse(Console.ReadLine());

        Console.Write("How many speeding tickets do you have?");
        int speedTickets = int.Parse(Console.ReadLine());

        // Elavate the boolean expression based on the business rules
        // Over 15 years old (age < 15)
        // Must not have any DUI's (hasDui)
        // Must not have more than 3 speeding tickets (speedingTickets <= 3)
        bool isQualified = (age > 15) && (!hasDui) && (speedTickets <= 3);

        // Print the boolean results

        Console.WriteLine("Applicant qualifies: " + isQualified);
    }
}
