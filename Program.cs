using System;

class MyProgramme
{
    static void Main()
    {

        // Reading two numbers from the user
        Console.Write("Enter the first number: ");
        int number1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter the second number: ");
        int number2 = Convert.ToInt32(Console.ReadLine());

        // Basic mathematical operations
        int addition = number1 + number2;
        int subtraction = number1 - number2;
        int multiplication = number1 * number2;

    
        Console.WriteLine("Addition: " + addition);
        Console.WriteLine("Subtraction: " + subtraction);
        Console.WriteLine("Multiplication: " + multiplication);

        // Division with zero check
        if (number2 != 0)
        {
            double division = (double)number1 / number2;
            Console.WriteLine("Division: " + division);
        }
        else
        {
            Console.WriteLine("Division is not possible because the second number is zero.");
        }

        // Simple if condition
        Console.WriteLine("\n===== IF CONDITION =====");

        if (number1 > 0)
        {
            Console.WriteLine("The first number is positive.");
        }

        // If-else condition
        Console.WriteLine("\n===== IF-ELSE CONDITION =====");

        if (number1 % 2 == 0)
        {
            Console.WriteLine("The first number is even.");
        }
        else
        {
            Console.WriteLine("The first number is odd.");
        }

        // If-else-if condition
        Console.WriteLine("\n===== ELSE-IF CONDITION =====");

        if (number1 > number2)
        {
            Console.WriteLine("The first number is greater than the second number.");
        }
        else if (number1 < number2)
        {
            Console.WriteLine("The second number is greater than the first number.");
        }
        else
        {
            Console.WriteLine("Both numbers are equal.");
        }

        // For loop
        Console.WriteLine("\n===== FOR LOOP =====");

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("For loop number: " + i);
        }

        // While loop
        Console.WriteLine("\n===== WHILE LOOP =====");

        int j = 1;

        while (j <= 5)
        {
            Console.WriteLine("While loop number: " + j);
            j++;
        }

        // Do-while loop
        Console.WriteLine("\n===== DO-WHILE LOOP =====");

        int k = 1;

        do
        {
            Console.WriteLine("Do-while loop number: " + k);
            k++;
        }
        while (k <= 5);

        Console.WriteLine("\nProgram completed successfully.");
    }
}
