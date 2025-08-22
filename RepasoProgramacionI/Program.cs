using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepasoProgramacionI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1)Dos numeros");
            Console.WriteLine("2)Tabla");
            Console.WriteLine("3)numeros del 1 al 50");
            Console.WriteLine("4)Impares del 50 al 1");
            Console.WriteLine("5)FizzBuzz");

            int opc = Convert.ToInt32(Console.ReadLine());

            switch (opc)
            {
                case 1:
                    //ejercicio 1
                    break;
                case 2: 
                    //ejercicio 2
                    break;
                case 3: 
                    //ejercicio 3
                    break;
                case 4: 

                    //ejercicio 4
                    break;
                case 5: 
                    //ejercicio 5
                    break;
                default:
                    Console.WriteLine("No valido");
                    break;
            }
            Console.ReadKey();
        }
    }
}
