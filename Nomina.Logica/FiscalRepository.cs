using Nomina.Datos.Interfaces;
using Nomina.Entidades;
using Nomina.Logica.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Logica
{
    public class FiscalRepository : IFiscalRepository
    {
        private readonly IFiscalSQLRepository _repo;

        public FiscalRepository(IFiscalSQLRepository repo)
        {
            _repo = repo;
        }

        public DetalleImpuesto ObtenerRangoPorSueldo(decimal sueldo)
        {
            return _repo.ObtenerRangoPorSueldo(sueldo);
        }

        public DetalleImpuesto ObtenerSubsidioPorSueldo(decimal sueldo)
        {
            return _repo.ObtenerSubsidioPorSueldo(sueldo);
        }
    }
}
