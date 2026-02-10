namespace Задание_4._3._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ввидите имя");
            string Name = Console.ReadLine();

            for (int i = Name.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(Name[i] + " ");
            }
            Console.ReadKey();
        }
    }
}
