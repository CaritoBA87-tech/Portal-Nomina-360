using Nomina.Entidades.Modelo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Datos.Auth
{
    public interface IUsuarioRepository
    {
        Task<int> RegistrarUsuarioAsync(Usuario usuario);
        Task<Usuario> ObtenerUsuarioPorNombreAsync(string username);
    }
}
