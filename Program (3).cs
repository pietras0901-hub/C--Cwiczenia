namespace lek1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x;
            x = 5;
            int y;
            y = F(x); 
        }

        static int F(int x)
        {
            int y = x + 5;
            return y;
        }
    }
}