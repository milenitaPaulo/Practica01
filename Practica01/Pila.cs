using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01
{
    public class Pila : Icoleccionable 
    {
        private List<Icomparable> pila;
        public Pila()
        { 
            this.pila = new List<Icomparable>();
        }
        //metodos de la interfaz
        public int cuantos()
        {
             return this.pila.Count();
        }
        public Icomparable minimo()
        {
            Icomparable min = this.pila[0];  
            foreach (Icomparable elem in this.pila)// cada elemento de la pila es un Icomparable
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
            Icomparable max = this.pila[0];
            foreach (Icomparable elem in this.pila)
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
            this.pila.Add(comparable);
        }
        public bool contiene(Icomparable comparable)
        {
            foreach (Icomparable elem in this.pila)
            {
                if (elem.sosIgual(comparable))
                {
                    return true;
                }
            }
            return false;
        }

        //metodos propios
        public Icomparable desapilar()
        {
            // Verificamos si la pila tiene elementos 
            if (this.pila.Count == 0)
            {
                return null;
            }
            // Obtenemos el último elemento
            Icomparable ultimoElemento = this.pila[this.pila.Count - 1];

            // Removemos el último elemento de la lista
            this.pila.RemoveAt(this.pila.Count - 1);
            // Devolvemos el elemento que acabamos de desapilar
            return ultimoElemento;
        }
        public Icomparable verTope()
        {
            // Verificamos si la pila tiene elementos
            if (this.pila.Count == 0)
            {
                return null;
            }
            // Devolvemos el último elemento sin removerlo
            return this.pila[this.pila.Count - 1];
        }
        public void vaciar()
        {
            this.pila.Clear();


        }
    }
}
