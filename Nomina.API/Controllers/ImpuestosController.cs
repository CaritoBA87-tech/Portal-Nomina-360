using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Datos.CodeFirst;
using Nomina.Logica;
using Nomina.Logica.Interfaces;
using System.Net.NetworkInformation;

namespace Nomina.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImpuestosController : Controller
    {
        private readonly IFiscalRepository _fiscalRepository;

        public ImpuestosController(IFiscalRepository fiscalRepository)
        {
            _fiscalRepository = fiscalRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] decimal sueldo)
        {
            CalculadoraISR calculadora = new CalculadoraISR(_fiscalRepository);
            var resultado = calculadora.CalcularImpuestoQuincenal(sueldo);
            return Ok(resultado);
        }
    }
}
