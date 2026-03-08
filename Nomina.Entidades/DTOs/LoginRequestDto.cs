using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Entidades.DTOs
{
    public class LoginRequestDto
    {
        public string Usuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }
}
