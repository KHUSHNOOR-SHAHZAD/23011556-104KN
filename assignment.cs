using System;
class Assignment1
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== Programming Assignment Menu =====");
            Console.WriteLine("1. Even or Odd Checker");
            Console.WriteLine("2. Simple Calculator");
            Console.WriteLine("3. Grade Evaluator");
            Console.WriteLine("4. Sum of Natural Numbers");
            Console.WriteLine("5. Multiplication Table");
            Console.WriteLine("6. Factorial Calculator");
            Console.WriteLine("7. Reverse a Number");
            Console.WriteLine("8. Array - Find Maximum and Minimum");
            Console.WriteLine("9. Array - Count Even and Odd Numbers");
            Console.WriteLine("10. Array - Search Element");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());

            Console.WriteLine(); // Line break

            switch (choice)
            {
                case 1:
                    EvenOrOddChecker();
                    break;
                case 2:
                    SimpleCalculator();
                    break;
                case 3:
                    GradeEvaluator();
                    break;
                case 4:
                    SumOfNaturalNumbers();
                    break;
                case 5:
                    MultiplicationTable();
                    break;
                case 6:
                    FactorialCalculator();
                    break;
                case 7:
                    ReverseNumber();
                    break;
                case 8:
                    ArrayMaxMin();
                    break;
                case 9:
                    CountEvenOdd();
                    break;
                case 10:
                    SearchElement();
                    break;
                case 0:
                    Console.WriteLine("Exiting the program. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }

            Console.WriteLine("\n----------------------------------------\n");

        } while (choice != 0);
    }

    // 1. Even or Odd Checker
    static void EvenOrOddChecker()
    {
        Console.Write("Enter a number: ");
        int num = int.Parse(Console.ReadLine());
        if (num % 2 == 0)
            Console.WriteLine($"{num} is Even");
        else
            Console.WriteLine($"{num} is Odd");
    }

    // 2. Simple Calculator
    static void SimpleCalculator()
    {
        Console.Write("Enter first number: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter operator (+, -, *, /): ");
        char op = Convert.ToChar(Console.ReadLine());
        Console.Write("Enter second number: ");
        double b = Convert.ToDouble(Console.ReadLine());

        switch (op)
        {
            case '+': Console.WriteLine($"Result = {a + b}"); break;
            case '-': Console.WriteLine($"Result = {a - b}"); break;
            case '*': Console.WriteLine($"Result = {a * b}"); break;
            case '/':
                if (b != 0) Console.WriteLine($"Result = {a / b}");
                else Console.WriteLine("Cannot divide by zero!");
                break;
            default:
                Console.WriteLine("Invalid operator!");
                break;
        }
    }

    // 3. Grade Evaluator
    static void GradeEvaluator()
    {
        Console.Write("Enter marks (0–100): ");
        int marks = int.Parse(Console.ReadLine());

        if (marks >= 85)
            Console.WriteLine("Grade: A");
        else if (marks >= 70)
            Console.WriteLine("Grade: B");
        else if (marks >= 55)
            Console.WriteLine("Grade: C");
        else if (marks >= 40)
            Console.WriteLine("Grade: D");
        else
            Console.WriteLine("Grade: F");
    }

    // 4. Sum of Natural Numbers
    static void SumOfNaturalNumbers()
    {
        Console.Write("Enter n: ");
        int n = int.Parse(Console.ReadLine());
        int sum = 0;
        for (int i = 1; i <= n; i++)
            sum += i;
        Console.WriteLine($"Sum of numbers from 1 to {n} = {sum}");
    }

    // 5. Multiplication Table
    static void MultiplicationTable()
    {
        Console.Write("Enter a number: ");
        int num = int.Parse(Console.ReadLine());
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{num} x {i} = {num * i}");
    }

    // 6. Factorial Calculator
    static void FactorialCalculator()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());
        long fact = 1;
        int i = 1;

        while (i <= n)
        {
            fact *= i;
            i++;
        }

        Console.WriteLine($"Factorial of {n} = {fact}");
    }

    // 7. Reverse a Number
    static void ReverseNumber()
    {
        Console.Write("Enter a number: ");
        int num = int.Parse(Console.ReadLine());
        int rev = 0;
        while (num > 0)
        {
            int digit = num % 10;
            rev = rev * 10 + digit;
            num /= 10;
        }
        Console.WriteLine($"Reversed number = {rev}");
    }

    // 8. Array - Find Maximum and Minimum
    static void ArrayMaxMin()
    {
        int[] arr = new int[10];
        Console.WriteLine("Enter 10 numbers:");
        for (int i = 0; i < 10; i++)
            arr[i] = int.Parse(Console.ReadLine());

        int max = arr[0], min = arr[0];
        for (int i = 1; i < 10; i++)
        {
            if (arr[i] > max) max = arr[i];
            if (arr[i] < min) min = arr[i];
        }

        Console.WriteLine($"Maximum = {max}");
        Console.WriteLine($"Minimum = {min}");
    }

    // 9. Array - Count Even and Odd Numbers
    static void CountEvenOdd()
    {
        int[] arr = new int[10];
        int even = 0, odd = 0;
        Console.WriteLine("Enter 10 numbers:");
        for (int i = 0; i < 10; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
            if (arr[i] % 2 == 0)
                even++;
            else
                odd++;
        }

        Console.WriteLine($"Even numbers: {even}");
        Console.WriteLine($"Odd numbers: {odd}");
    }

    // 10. Array - Search Element
    static void SearchElement()
    {
        int[] arr = new int[10];
        Console.WriteLine("Enter 10 numbers:");
        for (int i = 0; i < 10; i++)
            arr[i] = int.Parse(Console.ReadLine());

        Console.Write("Enter number to search: ");
        int target = int.Parse(Console.ReadLine());
        bool found = false;

        for (int i = 0; i < 10; i++)
        {
            if (arr[i] == target)
            {
                found = true;
                break;
            }
        }

        Console.WriteLine(found ? "Element found!" : "Element not found!");
    }
}
