namespace Task1_Csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your name: ");
            string studentName = Console.ReadLine();

            Console.WriteLine("Enter your exam score: ");
            double score = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter your attendance rate: ");
            double attendance = Convert.ToDouble(Console.ReadLine());


            if (score < 0 || score > 100 || attendance < 0 || attendance > 100)
            {
                Console.WriteLine("Invalid Input: values must be between 0 and 100.");
            }
            else if (attendance < 75)
            {
                Console.WriteLine("status: failed - reason:low attendance rate");
            }
            else
            {
                Console.WriteLine($"student Name:{studentName}");
                if (score >= 90)
                {
                    Console.WriteLine("Grade: A (Excellent)");
                }
                else if (score >= 80)
                {
                    Console.WriteLine("Grade: B (Very Good)");
                }
                else if (score >= 70)
                {
                    Console.WriteLine("Grade: B (Good)");
                }
                else if (score >= 60)
                {
                    Console.WriteLine("Grade: B (Pass)");
                }
                else
                {
                    Console.WriteLine("Grade: F (Fail)");
                }
            }
        }
    }
}
