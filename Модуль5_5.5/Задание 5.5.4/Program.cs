namespace Задание_5._5._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Напишите что-то: ");
            var mod = Console.ReadLine();
            Console.WriteLine("Число повтоений? ");
            var num = int.Parse(Console.ReadLine());

            Echo(mod, num);
        }

        static void Echo(string saidworld, int deep)
        {
            var str = saidworld;
            Console.WriteLine(str);
            if (str.Length > 2)
            {
                str.Remove(0, 2);
            }
            Console.BackgroundColor = (ConsoleColor)deep;
            Console.WriteLine(".." + str);
            if (deep > 2)
            {
                Echo(str, deep - 1);
            }

        }
    }
}
