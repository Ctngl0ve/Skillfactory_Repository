namespace Задание_5._1._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Напишите программу, которая в цикле вызывает метод ShowColor(),
            //записывает его значение в массив из трех цветов favcolors,
            //а потом отображает значения этого массива. 

            string[] favcolors = new string[3];
            Console.WriteLine("Введите ваши цвета(3): ");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Ваш цвет {i + 1}");
                ShowColor();
                Console.WriteLine("Записан");
            }
            Console.WriteLine("Спасибо за информацию");
        }

        static string ShowColor()
        {
            return Console.ReadLine();

        }
    }
}
