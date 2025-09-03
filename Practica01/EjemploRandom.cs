using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01
{
    public class Ejemplo
    {
        private Random randomUnicoDeInstancia = new Random();

        public Ejemplo(Random r = null)
        {
            if (r != null)
                randomUnicoDeInstancia = r;
        }

        public void testRandomUnico()
        {
            for (int x = 1; x <= 10; x++)
                Console.Write(randomUnicoDeInstancia.Next(100) + " - ");
            Console.WriteLine("\n");
        }

        public void testRandomSerieRepetida()
        {
            Random randomSerieRepetida = new Random();
            for (int x = 1; x <= 10; x++)
                Console.Write(randomSerieRepetida.Next(100) + " - ");
            Console.WriteLine("\n");
        }

        public void testRandomIguales()
        {
            for (int x = 1; x <= 10; x++)
            {
                Random randomIguales = new Random();
                Console.Write(randomIguales.Next(100) + " - ");
            }
            Console.WriteLine("\n");
        }
    }

}
