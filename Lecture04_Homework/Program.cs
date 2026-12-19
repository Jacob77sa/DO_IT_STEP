namespace Lecture04_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1 - Multiplication Table 

            //int number;

            //Console.Write("Input a number: ");
            //while (!int.TryParse(Console.ReadLine(), out number))
            //{
            //    Console.Write("Invalid input. Please enter a valid integer: ");
            //}

            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine($"{number} * {i} = {number * i}");
            //}

            #endregion

            #region Task 2 - Sum of Even Numbers

            //int number;

            //Console.Write("Input an integer: ");
            //while (!int.TryParse(Console.ReadLine(), out number))
            //{
            //    Console.Write("Invalid input. Please enter a valid integer: ");
            //}

            //int sum = 0;

            //if (number >= 0)
            //{
            //    for (int i = 0; i <= number; i += 2)
            //    {
            //        sum += i;
            //    }
            //}
            //else
            //{
            //    for (int i = 0; i >= number; i -= 2)
            //    {
            //        sum += i;
            //    }
            //}

            //Console.WriteLine($"Sum of even numbers from 0 to {number} is: {sum}");

            #endregion

            #region Task 3 - Guess the Random Number

            //Random random = new Random();
            //int secretNumber = random.Next(1, 101);
            //int guess = 0;
            //int attempts = 0;

            //Console.WriteLine("Guess the secret number between 1 and 100!");

            //while (guess != secretNumber)
            //{
            //    Console.Write("Enter your guess: ");
            //    if (!int.TryParse(Console.ReadLine(), out guess))
            //    {
            //        Console.WriteLine("Invalid input. Please enter a valid integer.");
            //        continue;
            //    }

            //    attempts++;

            //    if (guess < secretNumber)
            //    {
            //        Console.WriteLine("Too low! Try again.");
            //    }
            //    else if (guess > secretNumber)
            //    {
            //        Console.WriteLine("Too high! Try again.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"Congratulations! You guessed the number {secretNumber} in {attempts} attempts.");
            //    }
            //}

            #endregion
        }
    }
}