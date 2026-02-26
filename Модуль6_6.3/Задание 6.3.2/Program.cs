namespace Задание_6._3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bus bus = new Bus();
            bus.PrintStatus();
        }
    }
    class Bus
    {
        public int? Load;

        public void PrintStatus()
        {
            var Count = Console.ReadLine();
            bool yesOrNor = int.TryParse(Count, out int i);
            Load = i;

            Console.WriteLine($"Количество пассажиров: {Load ?? 0}");

        }
    }
}
