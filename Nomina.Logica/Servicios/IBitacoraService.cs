using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Logica.Servicios
{
    public interface IBitacoraService
    {
        void Registrar(string usuario, decimal sueldo);
    }
}
