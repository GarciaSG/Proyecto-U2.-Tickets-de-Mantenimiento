using SIstemaReportes_Core.Common.Enumms;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class CreateReporteDTO
    {
        public string Descripcion { get; set; } = null!;
        public int IdTipoProblema { get; set; }
        public int IdLugar { get; set; }
        public Urgencia Urgencia { get; set; }
    }
}
