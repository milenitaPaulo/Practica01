using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Practica01
{
    public class ColeccionMultiple : Icoleccionable
    {
       private Pila laPila;
       private Cola laCola;

       public ColeccionMultiple(Pila p, Cola c)
       {
            this.laPila = p;
            this.laCola = c;
        }
        //metodos de la interfaz
        public int cuantos()
        {
            int cantidadPila = this.laPila.cuantos();
            int cantidadcola = this.laCola.cuantos();
            int total = cantidadPila + cantidadcola;
            return total;
        }

        public Icomparable minimo()
        {
            if ((this.laPila.cuantos()) > 0 && (this.laCola.cuantos()) > 0)
            {
                Icomparable minPila = this.laPila.minimo();
                Icomparable minCola = this.laCola.minimo();
                if (minPila.sosMenor(minCola))
                {
                    return minPila;
                }
                else
                {
                    return minCola;
                }
            }
            else if (this.laPila.cuantos() > 0)
            {
                return this.laPila.minimo();
            }
            else if (this.laCola.cuantos() > 0)
            {
                return this.laCola.minimo();
            }
            else
            {
                throw new Exception("La coleccion multiple esta vacia ");
            }
        }

        public Icomparable maximo()
        {
            if ((this.laPila.cuantos() > 0) && (this.laCola.cuantos() > 0))
            {
                Icomparable maxPila = this.laPila.maximo();
                Icomparable maxCola = this.laCola.maximo();

                if (maxPila.sosMayor(maxCola))
                {
                    return maxPila;
                }
                else
                {
                    return maxCola;
                }
            }
            else if (this.laPila.cuantos() > 0)
            {
                return this.laPila.maximo();
            }
            else if (this.laCola.cuantos() > 0)
            {
                return this.laCola.maximo();
            }
            
            else
            {
                
                throw new InvalidOperationException("La colección múltiple está vacía ");
            }
        }
        public void agregar(Icomparable comparable)
        {
            // no hace nada
        }
        public bool contiene(Icomparable comparable)
        {
            return (laPila.contiene(comparable) || laCola.contiene(comparable));
        }



    }
}
