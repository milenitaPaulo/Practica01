using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01
{
    public  interface Icoleccionable
    {
        int cuantos ();
        Icomparable minimo ();
        Icomparable maximo();
        void agregar (Icomparable comparable);
        bool contiene(Icomparable comparable);
    }
}
