namespace Задание_4._4._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var (name, age) = ("Евджения", 27);
            Console.WriteLine($"Мое имя: {name} \nВозраст: {age}");

            (string names, int ages) anketa;

            Console.WriteLine("Ввидите имя: ");
            anketa.Item1 = Console.ReadLine();
            Console.WriteLine("Ваш возраст: ");
            anketa.Item2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Ваше имя: {anketa.Item1} \nВозраст: {anketa.Item2}");

        }
    }
}
