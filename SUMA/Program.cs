using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUMA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Ingrese el valor 1");
            int numero1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el valor 2");
            int numero2 = int.Parse(Console.ReadLine());

            int suma = numero1 + numero2;
            Console.WriteLine("La suma es: " + suma);
        }
    }
}
