using System;

class Program
{
    static void Main(string[] args)
    {
        // 1. Hello World
        Console.WriteLine(" 1. Hello World ");
        Console.WriteLine("Hello, World!");

        // 2. Adding Two Numbers
        Console.WriteLine("\n 2. Adding Two Numbers");
        int num1 = 10;
        int num2 = 20;
        int sum = num1 + num2;
        Console.WriteLine($"{num1} + {num2} = {sum}");

        // 3. Taking Input from User and Displaying it Back
        Console.WriteLine("\n 3. User Input ");
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        Console.WriteLine($"You entered: {name}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}