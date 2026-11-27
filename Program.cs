namespace Iteration_9C1_26_27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int total = 0;
            //for (int i=0; i<7; i++) 
            //{
            //    Console.WriteLine(i);
            //    int maxTemp = Convert.ToInt32(Console.ReadLine());
            //    total += maxTemp;
            //}
            //double averageTemp = total / 7.0;
            //Console.WriteLine("This week's average is "+ averageTemp);

            //int lowerNum = Convert.ToInt32(Console.ReadLine());
            //int upperNum = Convert.ToInt32(Console.ReadLine());
            //for (int i = lowerNum; i <= upperNum; i++)
            //{
            //    Console.WriteLine(i);
            //}
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            string fact = "Mr Milton is the best and modest";
            Console.WriteLine(fact);
            foreach(char c in fact)
            {
                Console.WriteLine(c);
            }

            for (int c = 0;c < fact.Length; c++)
            {
                Console.WriteLine(fact[c]);
            }
            
        }
    }
}
