using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Entidades
{
    public class DetalleImpuesto
    {
        public decimal LimiteInferior { get; set; }
        public decimal CuotFija { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Resultado { get; set; }
    }
}
