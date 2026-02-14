namespace Задание_5._3._11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        static int SumNumbers(ref int num1, in int num2, out int num3, int num4)
        {
            return num3 = num1 + num2;
          
        }
    }
}
