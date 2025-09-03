using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01
{
    public class Numero : Icomparable
    {
        private int valor;
        public Numero(int v)//constructor
        {
            this.valor = v;
        }



        public override string ToString() //para que me devuelva el valor en vez del tipo de dato
        {
            return this.valor.ToString();
        }

        public int Valor
        {
             get { return this.valor; }
        }


        public bool sosIgual(Icomparable comparable)
        {
            return valor == ((Numero)comparable).Valor;
        }
        public bool sosMenor(Icomparable comparable)
        {
            return valor < ((Numero)comparable).Valor;
        }
        public bool sosMayor(Icomparable comparable)
        {
            return valor > ((Numero)comparable).Valor;
        }
    }
}
