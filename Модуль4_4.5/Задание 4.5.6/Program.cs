namespace Задание_4._5._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (string Name, string LastName, string Login, int LenghtLogin, bool Pet, double Age, string[] Colors) User;

            for (int j = 0; j < 2; j++)
            {
                Console.WriteLine("Введите имя");
                User.Item1 = Console.ReadLine();

                Console.WriteLine("Введите фамилию");
                User.Item2 = Console.ReadLine();

                Console.WriteLine("Введите логин");
                User.Item3 = Console.ReadLine();

                User.LenghtLogin = User.Item3.Length;

                Console.WriteLine("Есть ли у вас животные? Да или Нет");
                if (Console.ReadLine() == "Да") User.Pet = true;

                Console.WriteLine("Введите возраст пользователя");
                User.Age = Convert.ToDouble(Console.ReadLine()); //Double.Parse(Console.ReadLine());

                User.Colors = new string[3];
                Console.WriteLine("Введите три любимых цвета пользователя");
                for (int i = 0; i < User.Colors.Length; i++)
                {
                    User.Colors[i] = Console.ReadLine();
                }
            }
        }
    }
}
