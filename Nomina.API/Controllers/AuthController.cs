using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nomina.Entidades.DTOs;
using Nomina.Logica.Auth;
using Nomina.Logica.Seg;

namespace Nomina.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService, ITokenService tokenService)
        {
            _tokenService = tokenService;
            _authService = authService;
        }

        //Registrar un nuevo usuario
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] UsuarioRegistroDTO dto)
        {
            var id = await _authService.RegistrarUsuario(dto);

            //Retorna el id del usuario creado
            return Ok(new { mensaje = "Usuario creado", id });
        }

        //Login del usuario - Retorna un Json Web Token
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            //Validar las credenciales ingresadas
            var usuario = await _authService.ValidaUsuario(dto);

            //Si no se pudo obtener el usuario por nombre y/o contraseñas incorrectas
            if (usuario == null)
            {
                return Unauthorized("Usuario y/o contraseñas incorrectas");
            }

            //Generar el token
            var token = _tokenService.CrearToken(usuario);
            return Ok(new { token });
        }
    }
}
