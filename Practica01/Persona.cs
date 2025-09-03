using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace Practica01
    {
        public abstract class Persona : Icomparable
        {
            
            private string nombre; 
            private Numero dni; 
            public Persona(string n, int d)
            {
                this.nombre = n;
                this.dni = new Numero(d);  
        }

            public string Nombre
            
            { 
                get { return this.nombre; }
        }
            
            public int Dni 
            {
               get { return this.dni.Valor; } //es una propiedad de Numero 
            }
            


            public override string ToString() //para que me devuelva el valor en vez del tipo de dato
            {
                return "Nombre: " + this.nombre + " - DNI: " + this.dni;
            }



        // Comparamos las personas por DNI llamando a los metodos de Numero 
        public virtual bool sosIgual(Icomparable comparable)
        {
            Persona otraPersona = (Persona)comparable;
            return this.dni.sosIgual(otraPersona.dni);
        }

        public virtual bool sosMenor(Icomparable comparable)
        {
            Persona otraPersona = (Persona)comparable;
            return this.dni.sosMenor(otraPersona.dni);
        }

        public virtual bool sosMayor(Icomparable comparable)
        {
            Persona otraPersona = (Persona)comparable;
            return this.dni.sosMayor(otraPersona.dni);
        }

    }
}
        
    

