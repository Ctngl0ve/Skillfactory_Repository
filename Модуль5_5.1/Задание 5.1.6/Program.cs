namespace Задание_5._1._6
{
    internal class Program
    {
        static void Main(string[] args)
        {//Напишите программу, которая в цикле вызывает метод ShowColor(),
         //записывает его значение в массив из трех цветов favcolors,
         //а потом отображает значения этого массива.
         
            Console.WriteLine("Hello, World!");
        }

        static int[] GetArrayFromConsole()
        {
            var result = new int[5];

            for (int i = 0; i < result.Length; i++)
            {
                Console.WriteLine("Введите элемент массива номер {0}", i + 1);
                result[i] = int.Parse(Console.ReadLine());
            }

            return result;
        }
    }
}
