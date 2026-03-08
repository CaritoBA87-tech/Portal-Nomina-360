using Nomina.Entidades;
using Nomina.Logica.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Tests
{
    public class FiscalRepositoryMock: IFiscalRepository
    {
        public DetalleImpuesto ObtenerRangoPorSueldo(decimal sueldo)
        {
            //Simular la lógica para obtener el rango de impuesto basado en el sueldo

            //Datos mock para un sueldo de 15000
            /*return new DetalleImpuesto()
            {
                LimiteInferior = 14644.65m,
                CuotFija = 1339.14m,
                Porcentaje = 17.92m
            };*/

            //Datos mock para un sueldo de 3000
            return new DetalleImpuesto()
            {
                LimiteInferior = 844.60m,
                CuotFija = 16.22m,
                Porcentaje = 6.40m
            };
        }

        public DetalleImpuesto ObtenerSubsidioPorSueldo(decimal sueldo)
        {
            return new DetalleImpuesto()
            {
                CuotFija = 535.64m,
            };
        }


    }
}
