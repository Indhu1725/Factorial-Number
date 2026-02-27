namespace Factorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number:");
            int n = int.Parse(Console.ReadLine());
            long fact = 1;
            
            for(int i=1; i<=n;i++)
            {
                fact *= i;

            }
            Console.WriteLine($"Factorial of {n} is:{fact}");
        }
    }
}
