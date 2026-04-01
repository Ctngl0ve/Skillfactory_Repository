namespace Задание_7._5._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 1;
            int b = 2;
            Helper.Swap(ref a, ref b);
            Console.WriteLine($"{a}{b}");

        }
    }

    //Summary
    //Создайте класс Helper и определите в нем статический метод Swap типа void, который принимает 2 переменные типа int и меняет их значения местами.
    //Summary
    class Helper
    {

        public static void Swap(ref int a, ref int b)
        {
            int c = 0;
            c = a; a = b; b = c;
        }
    }
}
