using Nomina.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Logica.Interfaces
{
    public interface IFiscalRepository
    {
        DetalleImpuesto ObtenerRangoPorSueldo(decimal sueldo);
        DetalleImpuesto ObtenerSubsidioPorSueldo(decimal sueldo);
    }
}
