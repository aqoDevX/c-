namespace tasklar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int eded = 7481;
            int enBoyuk = 0;

            while (eded > 0)
            {
                int qaliq = eded % 10; 
                if (qaliq > enBoyuk)
                {
                    enBoyuk = qaliq;
                }
                eded = eded / 10; 
            }
            Console.WriteLine(enBoyuk);

        }
    }
}
