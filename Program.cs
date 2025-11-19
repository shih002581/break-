namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int j = 25;
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(i);
                if (i == j)
                {
                    break;
                }
            }
            //Console.WriteLine(i);
        }
    }
}
