namespace Задание_4._4._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (string Name, string Type, double Age, int NameCount) Pet;
            Console.WriteLine("Введите имя питомца: ");
            Pet.Item1 = Console.ReadLine();
            Console.WriteLine("Введите тип питомца(собака, кошка и тд): ");
            Pet.Item2 = Console.ReadLine();
            Console.WriteLine("Введите возраст питомца: ");

            Pet.Item4 = 0;
            Pet.Item3 = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < Pet.Item1.Length; i++)
            {
                Pet.Item4 += 1;
            }
            Console.WriteLine($"Символов в имени: {Pet.Item4}");
            Console.ReadKey();


        }
    }
}
