namespace Задание_6._2._8
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }

        class Rectangle
        {
            public int a;
            public int b;

            public Rectangle()
            {
                a = 6;
                b = 4;
            }
            public Rectangle(int x)
            {
                a = x;
                b = a;
            }
            public Rectangle(int x, int y)
            {
                a = x;
                b = y;
            }
            public int Square(int x, int y)
            {
                a = x; b = y;
                return x * y;
            }
        }

    }
}
