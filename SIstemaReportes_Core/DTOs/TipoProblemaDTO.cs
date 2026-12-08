using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class TipoProblemaDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public bool Activo { get; set; }
    }
}
