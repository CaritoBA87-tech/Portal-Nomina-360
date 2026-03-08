using Nomina.Logica.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Logica
{
    public class CalculadoraISR
    {
        private readonly IFiscalRepository _repo;

        public CalculadoraISR(IFiscalRepository repo)
        {
            _repo  = repo;
        }

        public decimal CalcularImpuestoQuincenal(decimal sueldoMensual)
        {
            if(sueldoMensual <= 0)
            {
                throw new ArgumentOutOfRangeException("El sueldo no puede ser negativo");
            }

            var datos = _repo.ObtenerRangoPorSueldo(sueldoMensual);

            var subsidio = _repo.ObtenerSubsidioPorSueldo(sueldoMensual);

            decimal excedente = sueldoMensual - datos.LimiteInferior;
            decimal impMarginal = excedente * (datos.Porcentaje / 100);
            decimal impDeterminadoMensual = impMarginal + datos.CuotFija;
            decimal isr = (impDeterminadoMensual - subsidio.CuotFija) / 2; //Quincenal
            return Math.Round(isr, 2);
        }
    }
}
