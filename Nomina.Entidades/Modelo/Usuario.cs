using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Entidades.Modelo
{
    public class Usuario
    {
        public int idUsuario { get; set; }
        public string Username { get; set; }
        public byte[] Passwd { get; set; }
        public byte[] Salt { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
    }
}
