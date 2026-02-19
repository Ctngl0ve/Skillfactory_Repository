using System;
using System.Diagnostics;

namespace Модуль5_5._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Здравствуйте! ");

            InfoUserConsoleWrite(InfoUser());

        }

        static (string, string, int, bool, int) InfoUser()
        {
            (string name, string lastName, int age, bool pet, int color) users;
            Console.WriteLine("Введите имя: ");
            var stringName = Console.ReadLine();
            ControlNameLastName(stringName);
            users.Item1 = stringName;

            Console.WriteLine("Введите Фамилию: ");
            var stringLastName = Console.ReadLine();
            ControlNameLastName(stringLastName);
            users.Item2 = stringLastName;

            Console.WriteLine("Введите возраст: ");
            var stringAge = Console.ReadLine();
            users.Item3 = ControlAge(stringAge);

            Console.WriteLine("Укажите, есть ли у вас питомцы: true or false");

            if ((bool.TryParse(Console.ReadLine(), out users.Item4)) == true)
            {
                Console.WriteLine("Укажите их количество: ");
                var intCountPet = ControlPet(Console.ReadLine());
                InfoPets(ref intCountPet);
            }

            Console.WriteLine("Введите количество любимых цветов: ");
            var maubyIntColor = Console.ReadLine();
            users.Item5 = ControlColor(maubyIntColor);
            InfoColor(ref users.Item5);

            return users;
        }

        static string[] InfoPets(ref int npets)
        {
            string[] namesPets = new string[npets];
            Console.WriteLine("Прошу, введите их имена: ");

            if (npets > 1)
            {
                for (int i = 0; i < npets; i++)
                {
                    Console.WriteLine($"Ваш {i + 1} питомец");
                    namesPets[i] = Console.ReadLine();
                }
            }
            else
            {
                namesPets[0] = Console.ReadLine();
            }

            return namesPets;

        }

        static int[] InfoColor(ref int ncolor)
        {
            int[] ints = new int[ncolor];

            if (ncolor > 1)
            {
                Console.WriteLine("Прошу, введите их цвета: ");
                for (int i = 0; i < ncolor; i++)
                {
                    Console.WriteLine($"Ваш {i + 1} цвет");
                    var consoleColor = Console.ReadLine();
                    ints[i]++;
                }
            }
            else
            {
                Console.WriteLine("Спасибо за участие в опросе!");
            }
            return ints;
        }

        static void InfoUserConsoleWrite(in (string, string, int, bool, int) nusers)
        {
            var VisualConsole = nusers;
            Console.WriteLine(VisualConsole);
        }

        static int ControlAge(string nage)
        {
            var sucsess = int.TryParse(nage, out var i);
            if (sucsess == true && i > 10 && i < 130)
            {
                return i;

            }
            else
            {
                Console.WriteLine("Введите верное значение вашего возраста: ");
                string newnage = Console.ReadLine();
                ControlAge(newnage);
            }
            return 0;


        }

        static int ControlPet(in string npets)
        {
            var sucsess = int.TryParse(npets, out var i);
            if (sucsess == true && i > 0 && i < 100) return i;
            else
            {
                Console.WriteLine("Введите верное значение количества петсов: ");
                string newnpets = Console.ReadLine();
                ControlPet(newnpets);
            }
            return 0;

        }
        static int ControlColor(in string ncolor)
        {
            var sucsess = int.TryParse(ncolor, out var i);
            if (sucsess == true && i == 0)
            {

                return 0;
            }
            else if (sucsess == true && i > 0 && i < 100) return i;
            else
            {
                Console.WriteLine("Введите числовое значение любимых цветов: ");
                string newncolor = Console.ReadLine();
                ControlColor(newncolor);
            }
            return 0;


        }

        static string ControlNameLastName(in string nname)
        {
            foreach (var n in nname)
            {
                if (!char.IsLetter(n))
                {
                    Console.WriteLine("Введите буквенное значение: ");
                    var newnname = Console.ReadLine();
                    ControlNameLastName(newnname);
                    return newnname;
                }
            }
            return nname;
        }

    }
}
