
namespace CSharpFundamentalsPractice.Basics
{
    public class ControlStructuresDemo
    {
        public static void Run()
        {
            int score = 85;

            if (score >= 90)
                Console.WriteLine("Excellent");
            else if (score >= 75)
                Console.WriteLine("Good");
            else
                Console.WriteLine("Needs Improvement");

            string grade = "B";
            switch (grade)
            {
                case "A":
                    Console.WriteLine("Outstanding");
                    break;
                case "B":
                    Console.WriteLine("Very Good");
                    break;
                case "C":
                    Console.WriteLine("Fair");
                    break;
                default:
                    Console.WriteLine("Unknown Grade");
                    break;
            }

            for (int i = 1; i <= 5; i++)
                Console.WriteLine($"Loop iteration {i}");

            int count = 3;
            while (count > 0)
            {
                Console.WriteLine($"Countdown: {count}");
                count--;
            }
        }
    }
}
