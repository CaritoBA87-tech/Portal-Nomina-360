using Nomina.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Datos.Interfaces
{
    public interface IFiscalSQLRepository
    {
        DetalleImpuesto ObtenerRangoPorSueldo(decimal sueldo);

        DetalleImpuesto ObtenerSubsidioPorSueldo(decimal sueldo);
    }
}
