namespace Задание_5._2._18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var arraynull = GetArrayFromConsole();
            ShowArray(arraynull);
        }
        static int[] GetArrayFromConsole(int n = 10)
        {
            int[] ints = new int[n];
            foreach (int i in ints)
            {
                Console.WriteLine("Заполните данные массива: ");
                ints[i] = i;

            }
            return ints;
        }
        static void ShowArray(int[] intsarray)
        {
            Array.Sort(intsarray);
            foreach (int i in intsarray)
            {
                Console.WriteLine(intsarray[i]);
            }
        }
    }
}
