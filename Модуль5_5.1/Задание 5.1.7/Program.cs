namespace Задание_5._1._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Модифицируйте метод из скринкаста:
            //после ввода массива с клавиатуры необходимо отсортировать массив и вывести его на экран. 

            int[] array = GetArrayFromConsole();
        }
        static int[] GetArrayFromConsole()
        {
            var result = new int[5];

            for (int i = 0; i < result.Length; i++)
            {
                Console.WriteLine("Введите элемент массива номер {0}", i + 1);
                result[i] = int.Parse(Console.ReadLine());
            }
            Array.Sort(result);
            for (int j = 0; j < result.Length; j++)
            {
                Console.WriteLine(result[j]);
            }

            return result;
        }
    }
}
