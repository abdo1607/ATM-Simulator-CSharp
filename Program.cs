using System.Numerics;

namespace ConsoleApp2
{
   class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                       ~this program simulate ATM");
            Console.WriteLine("                        ---------------------------");

            Console.Write(" enter name of user (Credit card) = ");
            string nameATN = Console.ReadLine();
            Console.WriteLine(" ------------------------------------------------------------ ");
            if (nameATN == "abdo")
            {
                Console.Write(" enter PIN code = ");
                int PIN = int.Parse(Console.ReadLine());
                Console.WriteLine(" ------------------------------------------------------------ ");
                if (PIN == 1234)
                {
                    Console.WriteLine("PIN is correctle");
                    Console.Write("Tell me how much money you want  ");
                    double mony = double.Parse(Console.ReadLine());
                    Console.WriteLine("please Wait........\n Done");
                }
                else
                    Console.WriteLine("PIN isNOT correctle");
            }
            else if (nameATN == "mahmoud")
            {
                Console.Write(" enter PIN code = ");
                int PIN = int.Parse(Console.ReadLine());
                Console.WriteLine(" ------------------------------------------------------------ ");
                if (PIN == 0000)
                {
                    Console.WriteLine("PIN is correctle ");
                    Console.Write("Tell me how much money you want  ");
                    double mony = double.Parse(Console.ReadLine());
                    Console.WriteLine("please Wait........\n Done");

                }
                else
                    Console.WriteLine("PIN isNOT correctle");
            }
            else if (nameATN == "dr kaled")
            {
                Console.Write(" enter PIN code = ");
                int PIN = int.Parse(Console.ReadLine());
                Console.WriteLine(" ------------------------------------------------------------ ");
                if (PIN == 1111)
                {
                    Console.WriteLine("PIN is correctle ");
                    Console.Write("Tell me how much money you want  ");
                    double mony = double.Parse(Console.ReadLine());
                    Console.WriteLine("please Wait........\n Done");

                }
                else
                    Console.WriteLine("PIN isNOT correctle");
            }
            else Console.WriteLine("NOT found THE USER");

        }
    }
}
