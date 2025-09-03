using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01
{
    public class Cola : Icoleccionable
    {
        private List<Icomparable> cola;
        public Cola()
        {
            this.cola = new List<Icomparable>();
        }
        
        
        //metodos de la interfaz
        public int cuantos()
        {
             return this.cola.Count();
        }
        public Icomparable minimo()
        {
            Icomparable min = this.cola[0];  
            foreach (Icomparable elem in this.cola)// cada elemento de la pila es un Icomparable
            {
                if (elem.sosMenor(min))
                {
                    min = elem;
                }
            }
            return min;  
        }
        public Icomparable maximo()
        {
            Icomparable max = this.cola[0];
            foreach (Icomparable elem in this.cola)
            {
                if (elem.sosMayor(max))
                {
                    max = elem;
                }
            }
            return max;
        }
        public void agregar(Icomparable comparable)
        {
            this.cola.Add(comparable);
        }
        public bool contiene(Icomparable comparable)
        {
            foreach (Icomparable elem in this.cola)
            {
                if (elem.sosIgual(comparable))
                {
                    return true;
                }
            }
            return false;
        }
        
        
        // metodo especifico de cola
        public Icomparable desencolar()
        {
            if (this.cola.Count == 0)
            {
                return null;
            }
            Icomparable primero = this.cola[0];
            this.cola.RemoveAt(0);
            return primero;
        }
        public Icomparable verPriemro()
        {
            if (this.cola.Count == 0)
            {
                return null;
            }
            return this.cola[0];
        }
        public bool estaVacia()
        {
            return this.cola.Count == 0;
        }
        public void vaciar()
        {
            this.cola.Clear();
        }




    }
}
