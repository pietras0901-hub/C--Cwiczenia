namespace lekcja_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Pdaj imię:");
            string imięUżytkownika = Console.ReadLine();

            Console.Clear();
            Console.WriteLine($"Witaj {imięUżytkownika}!");

        }
    }
}