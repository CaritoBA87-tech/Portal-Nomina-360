using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Datos.CodeFirst;
using Nomina.Logica;
using Nomina.Logica.Interfaces;
using Nomina.Logica.Servicios;
using System.Net.NetworkInformation;

namespace Nomina.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ImpuestosController : Controller
    {
        private readonly IFiscalRepository _fiscalRepository;
        private readonly IBitacoraService _bitacora;

        public ImpuestosController(IFiscalRepository fiscalRepository, IBitacoraService bitacora)
        {
            _fiscalRepository = fiscalRepository;
            _bitacora = bitacora;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] decimal sueldo)
        {
            CalculadoraISR calculadora = new CalculadoraISR(_fiscalRepository);
            var subsidio = calculadora.CalcularSubsidioPorSueldo(sueldo);
            var ISR = calculadora.CalcularISRPorSueldo(sueldo);
            var resultado = calculadora.CalcularImpuestoQuincenal(sueldo);

            _bitacora.Registrar(User.Identity.Name, sueldo);

            return Ok(new
            {
                resultado = resultado,
                subsidio = subsidio,
                isr = ISR
            });

        }
    }
}
