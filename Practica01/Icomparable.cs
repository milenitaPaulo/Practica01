using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01
{
    public interface Icomparable
    {
        bool sosIgual(Icomparable comparable);
        bool sosMenor(Icomparable comparable);
        bool sosMayor(Icomparable comparable);
    }
}
