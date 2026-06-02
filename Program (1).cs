using System.Reflection.Metadata.Ecma335;

namespace lek_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string imięUżytkownika;

            imięUżytkownika = "Edward";
            int liczbaNiePrzeczytanychWiadomości = 5;
            int liczbaPowiadomień = 7;
            Console.WriteLine($"Witaj {imięUżytkownika}! Masz {liczbaNiePrzeczytanychWiadomości} nie przeczytanych wiadomości oraz {liczbaPowiadomień} powiadomień");
        }

        static string GenerujPowitanieUżytkownika(string imięUżytkownika, int liczbaNiePrzeczytanychWiadomośc, int liczbaPowiadomień)
        {
            string output = ($"Witaj {imięUżytkownika}! Masz {liczbaNiePrzeczytanychWiadomości} nie przeczytanych wiadomości oraz {liczbaPowiadomień} powiadomień");
            return output;
        }
    }
}