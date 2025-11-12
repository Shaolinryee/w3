
namespace week3assignment.week3
{
    public class Operators
    {
        // Declare variables
        int a;
        int b;
        int sum;
        // Method to perform addition
        public void Add(int a, int b)
        {
            // Perform addition
            sum = a + b;
            Console.WriteLine("Addition : " + sum);
        }

        public void Subtract(int a, int b)
        {
            // Perform subtraction
            sum = a - b;
            Console.WriteLine("Subtraction: " + sum);
        }
        public void Multiply(int a, int b)
        {
            // Perform multiplication
            sum = a * b;
            Console.WriteLine("Multiplication: " + sum);
        }
        public void Divide(int a, int b)
        {
            // Perform division
            if (b != 0)
            {
                sum = a / b;
                Console.WriteLine("Division: " + sum);
            }
            else
            {
                Console.WriteLine("Error: Division by zero");
            }
        }
                public void OddEvenFinder()
        {
            Console.Write("Enter a number to check if it's odd or even: ");
            int number;
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Invalid input. Enter a number: ");
            }
            Console.WriteLine(number % 2 == 0 ? "Even" : "Odd");
        }
    }
}