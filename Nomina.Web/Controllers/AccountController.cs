using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Nomina.Web.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Nomina.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            //"MiAPI" está definido en Program.cs. Es la ruta de la API.
            _httpClient = httpClientFactory.CreateClient("MiAPI");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //Cuando se hace submit al formulario de login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/login", model); //Envía como JSON

            if (response.IsSuccessStatusCode)
            {
                //Leemos el token JWT de la respuesta
                var result = await response.Content.ReadFromJsonAsync<TokenResponse>(); //Convierte de JSON a objeto C#

                //Decodificar el token para ver que trae adentro
                var handler = new JwtSecurityTokenHandler(); //Crea una herramienta capaz de manipular tokens en formato JWT (JSON Web Token)
                var jwtToken = handler.ReadJwtToken(result.Token); //Toma la cadena de texto cifrada (result.Token) y la convierte en un objeto JwtSecurityToken. Esto permite acceder a los "Claims" (pedazos de información del usuario).

                var nombre = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Actor).Value; //Obtiene el nombre completo del usuario

                //Crear la identidad del usuario para el navegador
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, model.Usuario), //Username
                    new Claim(ClaimTypes.Actor, nombre), //Nombre completo del usuario
                    new Claim("TokenJWT", result.Token) //Token sin decodificar
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                //Iniciar sesión en MVC - Crear la cookie de autenticación
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));

                return RedirectToAction("Index", "Home"); //Redirige a la página principal
            }

            ViewBag.Error = "Usuario o contraseña incorrectos.";

            return View(model);
        }

        //Cerrar sesión
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
