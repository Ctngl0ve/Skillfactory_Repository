namespace Задание_4._5._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (string Name, string LastName, string Login, int LenghtLogin, bool Pet, double Age, string[] Colors) User;
            Console.WriteLine("Введите имя");
            User.Item1 = Console.ReadLine();

            Console.WriteLine("Введите фамилию");
            User.Item2 = Console.ReadLine();

            Console.WriteLine("Введите логин");
            User.Item3 = Console.ReadLine();

            User.LenghtLogin = User.Item3.Length;

            Console.WriteLine("Есть ли у вас животные? Да или Нет");
            if (Console.ReadLine() == "Да") User.Pet = true;


        }
    }
}
