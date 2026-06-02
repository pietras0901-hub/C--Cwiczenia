namespace lek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Hejo";
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Linia 1");
            Console.WriteLine("");
            Console.WriteLine("Linia 2");
            Console.WriteLine("Linia 3");
            Console.ResetColor();
            Console.Write("Naciśnij ");
            Console.ReadKey();
            Console.Clear();
            Console.Write("linia 4");
            Console.WriteLine("Linia 5");
        }
    }
}