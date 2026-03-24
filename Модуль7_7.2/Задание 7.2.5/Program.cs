namespace Задание_7._2._5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            DerivedClass obj = new DerivedClass();
            obj.Display();

        }
    }

    class BaseClass
    {
        public virtual void Display()
        {
            Console.WriteLine("Метод класса BaseClass");
        }
    }

    class DerivedClass : BaseClass
    {
        public override void Display()
        {
            base.Display();
            Console.WriteLine("Метод класса DerivedClass");
        }
    }
}
