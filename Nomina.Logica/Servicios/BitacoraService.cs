using Nomina.Datos.CodeFirst;
using Nomina.Datos.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Logica.Servicios
{
    public class BitacoraService : IBitacoraService
    {
        private readonly NominaDbContext _context;
        public BitacoraService(NominaDbContext context) => _context = context;

        public void Registrar(string usuario, decimal sueldo)
        {
            _context.bitacora.Add(new Bitacora { Usuario = usuario, Sueldo = sueldo, Fecha = DateTime.Now });
            _context.SaveChanges();
        }
    }
}
