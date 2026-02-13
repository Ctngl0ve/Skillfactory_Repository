namespace Задание_5._2._14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] newConsoleArray = GetArrayFromConsole();

            //Задание 5.2.16 (Измените размерность массива для метода GetArrayFromConsole на 3.)
            //var array = GetArrayFromConsole(3);

            int[] sortedarray = SortArray(newConsoleArray);
        }

        static int[] GetArrayFromConsole(int num = 5)
        {

            int[] consolearrays = new int[num];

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
