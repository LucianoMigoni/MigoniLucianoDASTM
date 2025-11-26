using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class DatosInvalidosException(string mensaje) : Exception(mensaje) { }
    public class ElementoEnLaBaseDeDatosException(string mensaje) : Exception(mensaje) { }
}
