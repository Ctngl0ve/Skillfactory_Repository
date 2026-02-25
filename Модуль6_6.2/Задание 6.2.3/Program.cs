namespace Задание_6._2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal animal = new Animal { type = "Сoбака", name = "Вольт", age = 4 };
        }


        struct Animal()
        {
            public string type;
            public string name;
            public int age;
        }

    }
}
