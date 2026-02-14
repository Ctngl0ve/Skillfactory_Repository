using System.Xml.Linq;

namespace Задание_5._3._3
{
    internal class Program
    {
        //Добавьте слово ref в метод
        //ChangeName перед именем параметра. Обратите внимание, что это слово нужно указать и в вызове метода.

        static void Main(string[] args)
        {

            string Name = "Ана";
            ChangeName(ref Name);
            Console.WriteLine(Name);
            Console.ReadLine();
        }
        static void ChangeName(ref string name)
        {
            name = Console.ReadLine();
        }
    }
}
