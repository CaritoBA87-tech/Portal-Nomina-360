using Nomina.Entidades.DTOs;
using Nomina.Entidades.Modelo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Logica.Auth
{
    public interface IAuthService
    {
        Task<int> RegistrarUsuario(UsuarioRegistroDTO dto);
        Task<Usuario> ValidaUsuario(LoginRequestDto dto);
    }
}
