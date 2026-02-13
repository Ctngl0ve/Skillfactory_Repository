using System.Xml.Linq;

namespace Задание_5._2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Добавьте код из юнита 4.4(Задание 4.4.2),
            //который получает данные пользователя, и исправьте метод ShowColor,
            //ему необходимо передать поле name кортежа.

            (string name, int age) anketa;

            Console.Write("Введите имя: ");
            anketa.name = Console.ReadLine();
            Console.Write("Введите возраст с цифрами: ");
            anketa.age = Convert.ToInt32(Console.ReadLine());

            string Name = ShowColor(anketa.Item1);

            Console.WriteLine("Ваше имя: {0}", Name);
            Console.WriteLine("Ваш возраст: {0}", anketa.age);

            Console.ReadKey();
        }

        static string ShowColor(string username)
        {
            return username;
        }
    }
}
