using Nomina.Entidades;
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

        /*public decimal CalcularISRPorSueldo(decimal sueldoMensual)
        {
            return _repo.ObtenerRangoPorSueldo(sueldoMensual);
        }*/

        public decimal CalcularSubsidioPorSueldo(decimal sueldoMensual)
        {
            return _repo.ObtenerSubsidioPorSueldo(sueldoMensual).CuotFija;
        }

        public decimal CalcularISRPorSueldo(decimal sueldoMensual)
        {
            var datos = _repo.ObtenerRangoPorSueldo(sueldoMensual);

            decimal excedente = sueldoMensual - datos.LimiteInferior;
            decimal impMarginal = excedente * (datos.Porcentaje / 100);
            decimal impDeterminadoMensual = impMarginal + datos.CuotFija;
            decimal isr = (impDeterminadoMensual) / 2; //Quincenal
            return Math.Round(isr, 2);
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
