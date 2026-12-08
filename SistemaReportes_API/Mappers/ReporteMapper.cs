using SistemaReportes_API.Models;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;

namespace SistemaReportes_API.Mappers
{
    public static class ReporteMapper
    {
        public static ReporteResumenDTO ToResumenDTO(this Reporte reporte, bool incluirDepartamento)
        {
            return new ReporteResumenDTO
            {
                Id = reporte.Id,
                Descripcion = reporte.Descripcion,
                Estado = reporte.Estado,
                Urgencia = reporte.Urgencia,
                FechaCreacion = reporte.FechaCreacion,
                Lugar = reporte.IdLugarNavigation.Nombre,
                TipoProblema =reporte.IdTipoProblemaNavigation.Nombre,
                Departamento = incluirDepartamento ? reporte.IdCuentaNavigation.Identificador : null
            };
        }
        public static ReporteDetalleDTO ToDetalleDTO(this Reporte reporte)
        {
            return new ReporteDetalleDTO
            {
                Id = reporte.Id,
                Descripcion = reporte.Descripcion,
                Estado = reporte.Estado,
                Urgencia = reporte.Urgencia,
                FechaCreacion = reporte.FechaCreacion,
                Departamento = reporte.IdCuentaNavigation.Identificador,
                Lugar = reporte.IdLugarNavigation.Nombre,
                TipoProblema = reporte.IdTipoProblemaNavigation.Nombre,

                Comentarios = reporte.Comentario
                    .OrderBy(c => c.FechaComentario)
                    .ThenBy(c => c.Id)
                    .Select(c => new ComentarioDetalleDTO
                    {
                        Id = c.Id,
                        Texto = c.Texto,
                        FechaComentario = c.FechaComentario,
                        Autor = c.IdCuentaAutorNavigation.Identificador
                    })
                    .ToList(),

                Historial = reporte.Historialreporte
                    .OrderBy(h => h.FechaEvento)
                    .ThenBy(h => h.Id)
                    .Select(h => new HistorialDetalleDTO
                    {
                        Id = h.Id,
                        TipoEvento = ((TipoEvento)h.TipoEvento).ToString(),
                        FechaEvento = h.FechaEvento,
                        ValorAnterior = h.ValorAnterior,
                        ValorNuevo = h.ValorNuevo,
                        Autor = h.IdCuentaAutorNavigation.Identificador
                    })
                    .ToList()
            };
        }
    }
}
