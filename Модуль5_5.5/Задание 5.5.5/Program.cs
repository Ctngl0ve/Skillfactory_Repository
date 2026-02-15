namespace Задание_5._5._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число: ");
            var n = int.Parse(Console.ReadLine());
            var result = Factor(n);
            Console.WriteLine(result);
            Console.ReadKey();
        }
        static decimal Factor(int x)
        {
            var fac = x;

            if (fac == 0 || fac == 1) return 1;
            else
            {
                return fac * Factor(fac - 1);
            }

        }
    }
}
