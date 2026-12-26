namespace Lecture06_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1 - Student Exam Analysis

            //bool IsValidScore(int score)
            //{
            //    return score >= 0 && score <= 100;
            //}

            //int[] scores = new int[3];

            //for (int i = 0; i < scores.Length; i++)
            //{
            //    int score;
            //    Console.Write($"Enter exam score #{i + 1} (0-100): ");
            //    while (!int.TryParse(Console.ReadLine(), out score) || !IsValidScore(score))
            //    {
            //        Console.Write("Invalid score. Please enter an integer between 0 and 100: ");
            //    }
            //    scores[i] = score;
            //}

            //double average = CalculateAverage(scores[0], scores[1], scores[2]);
            //string grade = GetGrade(average);
            //bool isPassed = IsPassed(average);

            //Console.WriteLine($"Average Score: {average:F2}");
            //Console.WriteLine($"Grade: {grade}");
            //Console.WriteLine($"Status: {(isPassed ? "Passed" : "Failed")}");

            #endregion

            #region Task 2 - Number Analysis

            //bool IsPositive(int num)
            //{
            //    return num > 0;
            //}

            //int number;
            //Console.Write("Enter an integer: ");
            //while (!int.TryParse(Console.ReadLine(), out number))
            //{
            //    Console.Write("Invalid input. Please enter a valid integer: ");
            //}

            //Console.WriteLine($"Is Even: {IsEven(number)}");
            //Console.WriteLine($"Is Prime: {IsPrime(number)}");
            //Console.WriteLine($"Digit Count: {CountDigits(number)}");
            //Console.WriteLine($"Reversed Number: {ReverseNumber(number)}");
            //Console.WriteLine($"Is Positive: {IsPositive(number)}");

            #endregion
        }

        #region Task 1 Methods

        //static double CalculateAverage(int score1, int score2, int score3)
        //{
        //    return (score1 + score2 + score3) / 3.0;
        //}

        //static string GetGrade(double average)
        //{
        //    if (average >= 90) return "A";
        //    else if (average >= 80) return "B";
        //    else if (average >= 70) return "C";
        //    else if (average >= 60) return "D";
        //    else if (average >= 50) return "E";
        //    return "F";
        //}

        //static bool IsPassed(double average)
        //{
        //    return average >= 50;
        //}

        #endregion

        #region Task 2 Methods

        //static bool IsEven(int number)
        //{
        //    return number % 2 == 0;
        //}

        //static bool IsPrime(int number)
        //{
        //    if (number <= 1) return false;

        //    for (int i = 2; i < number; i++)
        //    {
        //        if (number % i == 0)
        //        {
        //            return false;
        //        }
        //    }

        //    return true;
        //}

        //static int CountDigits(int number)
        //{
        //    if (number == 0) return 1;

        //    int count = 0;
        //    int temp = Math.Abs(number);

        //    while (temp > 0)
        //    {
        //        temp /= 10;
        //        count++;
        //    }

        //    return count;
        //}

        //static int ReverseNumber(int number)
        //{
        //    if (number == 0) return 0;

        //    int reversed = 0;
        //    int temp = Math.Abs(number);

        //    while (temp > 0)
        //    {
        //        int digit = temp % 10;
        //        reversed = reversed * 10 + digit;
        //        temp /= 10;
        //    }

        //    return number < 0 ? -reversed : reversed;
        //}

        #endregion
    }
}