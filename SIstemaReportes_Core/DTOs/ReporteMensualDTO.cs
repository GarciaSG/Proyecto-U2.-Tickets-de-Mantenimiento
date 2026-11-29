using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class ReporteMensualDTO
    {
        public int IdTipoProblema { get; set; }
        public string TipoProblema { get; set; } = null!;
        public int Total { get; set; }

    }
}
