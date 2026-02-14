namespace Задание_5._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double Age = 55;
            ChangeAge(Age);
            Console.WriteLine(Age);
            Console.ReadLine();
        }
        static void ChangeAge(double age)
        {
            age += 5;

        }
    }
}
