using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Nomina.Datos.CodeFirst
{
    public class Bitacora
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del usuario es obligatorio")]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "El sueldo es obligatorio")]
        public decimal Sueldo { get; set; }

        public DateTime Fecha { get; set; }
    }
}
