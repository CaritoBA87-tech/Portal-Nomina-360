using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace Nomina.Web.Controllers
{
    public class BaseController : Controller
    {
        // Método para agregar el token JWT en el encabezado de las solicitudes HTTP (con el tipo Bearer)
        protected void SetTokenHeader(HttpClient client)
        {
            //Buscar el claim que guardamos en el login
            var token = User.FindFirst("TokenJWT").Value;

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}
