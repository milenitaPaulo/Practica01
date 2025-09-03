using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Practica01
{
    public class Alumno : Persona
    {
        private Numero legajo;
        private double promedio;
        
        public Alumno(string n, int d, int l, double p) : base(n, d)
        {
            this.legajo = new Numero(l);
            this.promedio = p;
        }
        public Numero Legajo
        {
            get { return this.legajo; }
        }
        public double Promedio
        {
            get { return this.promedio; }
        }
        //USA LOS METODOS DE LA CLASE PADRE (PERSONA) PARA COMPARAR ALUMNOS POR DNI
    }
}
