namespace Задание_5._2._17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ShowArray();
        }

        static void ShowArray(bool sort = false, params int[] ints)
        {
            int[] array = new int[ints.Length];
            Console.WriteLine("Введите значения массива: ");
            for (int i = 0; i < ints.Length; i++)
            {
                array[i] = ints[i];
            }
            Console.WriteLine("Соритровать массив?");
            sort = bool.Parse(Console.ReadLine());
            if (sort == true) Array.Sort(array);
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);
            }

        }
    }
}
