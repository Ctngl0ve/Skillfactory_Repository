namespace Задание_6._5._2
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }

    public class Triangle
    {
        public int x;
        public int y;
        public int z;
        public int h;

        public int Perimeter()
        {
            return x + y + z;
        }

        public int Area()
        {
            return (x * h) / 2;
        }
    }
    public class Circe
    {
        public int r;

        public double Perimeter()
        {
            return 2 * Math.PI * r;
        }

        public double Area()
        {
            return Math.PI * (r * r);
        }


    }
    public class Rectangle
    {
        public int x;
        public int y;

        public double Perimeter()
        {
            return (x + y) * 2;
        }

        public double Area()
        {
            return x * y;
        }
    }
}
