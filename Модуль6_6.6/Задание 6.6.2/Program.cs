namespace Задание_6._6._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }



    class User
    {
        private int age;

        private string login;
        private string mail;

        public int Age
        {
            get
            {
                return age;
            }

            set
            {
                if (value < 18)
                {
                    Console.WriteLine("Возраст должен быть не меньше 18");
                }
                else
                {
                    age = value;
                }
            }
        }

        public string Login
        {
            get { return login; }
            set
            {
                if (login.Length < 3) Console.WriteLine("Логин должен быть более 3 символа длиной");
                else login = value;
            }
        }
        public string Mail
        {
            get { return mail; }
            set
            {
                foreach (var m in value)
                {
                    if (!(m == '@')) Console.WriteLine("Давай заново - тут нет @");
                    else mail = value;
                }
            }
        }
        public string Email
        {
            get => mail;
            set
            {
                if (!value.Contains('@')) Console.WriteLine("Давай заново - тут нет @");
                else mail = value;
            }
        }
    }
}
