namespace Задание_6._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var department = GetCurrentDepartment();

            if ((department?.Company?.Type == "Банк") && (department?.City?.Name == "Санкт-Петербург"))
            {
                Console.WriteLine($"У банка {department?.Company?.Name ?? "Неизвестная компания"} есть отделение в г.{department?.City?.Name ?? "неизвестном городе"}");
            }
        }

        static Department GetCurrentDepartment()
        {

            var department = new Department();

            string typeCompany = Console.ReadLine();
            string nameCompany = Console.ReadLine();
            string nameSity = Console.ReadLine();

            department.Company = new Company();
            department.City = new City();

            department.Company.Type = typeCompany;
            department.Company.Name = nameCompany;
            department.City.Name = nameSity;


            return department;
        }
    }
    class Department
    {
        public Company Company;
        public City City;
    }
    class Company
    {
        public string Type;
        public string Name;
    }
    class City
    {
        public string Name;
    }
}
