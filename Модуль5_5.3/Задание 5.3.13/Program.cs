namespace Задание_5._3._13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }


        static void SortArray(ref int[] array, out int[] sorteddesc, out int[] sortedasc)
        {
            sortedasc = SortArrayDesc(array);
            sortedasc = SortArrayAsc(array);
        }
        static int[] SortArrayDesc(int[] array)
        {
            Array.Reverse(array);
            return array;
        }
        static int[] SortArrayAsc(int[] array)
        {
            Array.Sort(array);
            return array;
        }
    }
}
