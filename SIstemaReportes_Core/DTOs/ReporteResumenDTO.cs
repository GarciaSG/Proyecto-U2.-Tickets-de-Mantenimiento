using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class ReporteResumenDTO
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = null!;
        public int Estado { get; set; }
        public int Urgencia { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Lugar { get; set; } = null!;
        public string TipoProblema { get; set; } = null!;
        public string? Departamento { get; set; }

    }
}
