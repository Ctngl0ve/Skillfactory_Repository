namespace Задание_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (string Name, string[] Dishes) User;

            Console.WriteLine("Введите имя: ");
            User.Item1 = Console.ReadLine();

            User.Item2 = new string[5];
            Console.WriteLine("Ввидите 5 любимых блюд: ");
            for (int i = 0; i < User.Item2.Length; i++)
            {
                Console.WriteLine($"Ваше блюдо {i + 1}");
                User.Item2[i] = Console.ReadLine();
            }

            Console.WriteLine("\nСпасибо за информацию");
            Console.ReadKey();

        }
    }
}
