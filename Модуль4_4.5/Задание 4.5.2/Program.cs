namespace Задание_4._5._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (string Name, string LastName, char Login, int LenghtLogin, bool Pet, double Age, string[] Colors) User;
            Console.WriteLine("Введите имя");
            User.Item1 = Console.ReadLine();

            Console.WriteLine("Введите фамилию");
            User.Item2 = Console.ReadLine();

            Console.WriteLine("Введите логин");
            User.Item3 = Convert.ToChar(Console.ReadLine());
        }
    }
}
