namespace Задание_4._3._15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { -1, 3, 2, -5, -9 };

            int count = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0)
                    count = count + 1;
            }

            Console.WriteLine(count);
        }
    }
}
