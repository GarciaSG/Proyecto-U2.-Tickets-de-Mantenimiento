using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class ReporteDetalleDTO : ReporteResumenDTO
    {
        public List<ComentarioDetalleDTO> Comentarios { get; set; } = new();
        public List<HistorialDetalleDTO> Historial { get; set; } = new();
    }

    public class ComentarioDetalleDTO
    {
        public int Id { get; set; }
        public string Texto { get; set; } = null!;
        public DateTime FechaComentario { get; set; }
        public string Autor { get; set; } = null!;
    }

    public class HistorialDetalleDTO
    {
        public int Id { get; set; }
        public string TipoEvento { get; set; } = null!;
        public DateTime FechaEvento { get; set; }
        public string? ValorAnterior { get; set; }
        public string? ValorNuevo { get; set; }
        public string Autor { get; set; } = null!;
    }
}
