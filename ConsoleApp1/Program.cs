using MathLibrary;
using ClassLibrary1;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator);
            int result = calc.Add(5, 3);
            Console.WriteLine(result);
            Siren sir = new Siren();
            sir.Sound();
           
            Console.WriteLine("Hello, World!");
        }
    }
}
