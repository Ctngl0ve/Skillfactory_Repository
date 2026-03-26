namespace Задание_7._3._3
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }

    abstract class ComputerPart
    {
        public abstract void Work();
    }

    class Processor : ComputerPart
    {
        public override void Work() { }
    }

    class MotherBoard : ComputerPart
    {
        public override void Work() { }
    }
    class GraphicCard : ComputerPart
    {
        public override void Work() { }
    }

}
