namespace Iteration_9C1_26_27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int total = 0;
            for (int i=0; i<7; i++) 
            {
                Console.WriteLine(i);
                int maxTemp = Convert.ToInt32(Console.ReadLine());
                total += maxTemp;
            }
            double averageTemp = total / 7.0;
            Console.WriteLine("This week's average is "+ averageTemp);
        }
    }
}
