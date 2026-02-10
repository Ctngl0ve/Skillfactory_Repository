namespace Задание_4._3._11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] array = { { 1, 2, 3 }, { 4, 5, 6 } };

            for (int i = 0; i < array.GetUpperBound(1) + 1; i++)
            {
                for (int j = 0; j < array.GetUpperBound(0) + 1; j++)
                {
                    Console.Write(array[j, i] + " ");
                }
            }

            Console.WriteLine();
        }
    }
}
