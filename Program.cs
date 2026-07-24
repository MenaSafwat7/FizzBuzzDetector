using System.Text;

namespace FizzBuzzDetector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringBuilder input = new StringBuilder();
            string line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                input.AppendLine(line);
            }

            string str = input.ToString();
            FizzBuzzDetector detector = new FizzBuzzDetector().getOverlappings(str);
            Console.WriteLine($"output string:\n{detector.output}");
            Console.WriteLine($"Count: {detector.count}");
         
            Console.ReadKey();
        }
    }
}