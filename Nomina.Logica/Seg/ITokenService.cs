using Nomina.Entidades.Modelo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Logica.Seg
{
    public interface ITokenService
    {
        string CrearToken(Usuario usuario);

    }
}
