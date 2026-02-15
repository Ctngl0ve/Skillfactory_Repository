namespace Задание_5._5._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число: ");
            var i = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите степень: ");
            var b = byte.Parse(Console.ReadLine());

            Console.WriteLine(PowerUp(i, b));
            Console.ReadKey();

        }

        private static int PowerUp(int N, byte pow)
        {
            if (pow == 0) return 1;
            else
            {
                if (pow == 1) return N;
                else
                {
                    return N * PowerUp(N, --pow);
                }
            }
        }
    }
}
