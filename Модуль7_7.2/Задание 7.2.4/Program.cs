namespace Задание_7._2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
    class BaseClass
    {
        public virtual int Counter
        {
            get;
            set;
        }
    }

    class DerivedClass : BaseClass
    {

        private int _counter;
        public override int Counter
        {
            get { return _counter; }
            set
            {
                if (Counter < 0)
                {
                    Console.WriteLine("Добавляемое число менее 0");
                }
                else
                {
                    _counter = value;
                }
            }
        }
    }
}
