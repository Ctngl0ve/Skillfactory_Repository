namespace Задание_5._2._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] newConsoleArray = GetArrayFromConsole();
            SortArray(newConsoleArray);
        }

        static int[] GetArrayFromConsole()
        {
            Console.WriteLine("Кол-во элемементов? ");
            int n = int.Parse(Console.ReadLine());
            int[] consolearrays = new int[n];

            for (int i = 0; i < consolearrays.Length; i++)
            {
                Console.WriteLine("Вводите значения массива: ");
                consolearrays[i] = int.Parse(Console.ReadLine());
                Console.WriteLine("Значение записано");
            }

            return consolearrays;
        }
        static int[] SortArray(int[] array)
        {
            Array.Sort(array);
            return array;
        }
    }
}
