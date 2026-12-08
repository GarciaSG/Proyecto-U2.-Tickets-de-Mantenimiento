using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class DepartamentoDTO
    {
        public int Id { get; set; }
        public string Identificador { get; set; } = null!;
        public bool Activo { get; set; }
    }
}
