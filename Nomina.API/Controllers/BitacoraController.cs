using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Datos.CodeFirst;
using Nomina.Datos.Data;

namespace Nomina.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BitacoraController : ControllerBase
    {
        private readonly NominaDbContext _context;

        public BitacoraController(NominaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetBitacoras()
        {
            var lista = _context.bitacora.ToList();
            return Ok(lista);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Bitacora bitacora)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.bitacora.Add(bitacora);

            await _context.SaveChangesAsync();

            return Ok(bitacora);
        }
    }
}
