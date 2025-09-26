using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1
{
    internal class Program
    {
        static void Main(string[] args)
            
        {
            int suma = 0;

            
            for (int numero = 100; numero <= 200; numero++)
            {
                
                if (numero % 2==0 && !(numero >= 150 && numero <= 176))
                {
                    
                    suma += numero;
                }
            }
            
            Console.WriteLine($"La suma de los números pares entre 100 y 200,");
            Console.WriteLine($"Excluyendo el rango 150-176, es: {suma}");
        }
    }
}
