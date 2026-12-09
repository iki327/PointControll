namespace PointControll
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Sisesta punktisumma: ");

            int punktisumma = int.Parse(Console.ReadLine()!);

            if (punktisumma >= 50)
            {
                Console.WriteLine("Tulemus: arvestatud.");
            }
            else
            {
                Console.WriteLine("Tulemus: harjuta veel.");
            }
        }
    }
}
