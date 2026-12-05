using Microsoft.EntityFrameworkCore;
using SistemaReportes_API.Data;
using SistemaReportes_API.Models;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;

namespace SistemaReportes_API.Repositories
{
    public class ReporteRepository : GenericRepository<Reporte>
    {
        public ReporteRepository(Data.SistemareportesmantenimientoContext context) : base(context)
        {
            
        }
        public Task<List<Reporte>> ListarPendientesAsync()
        {
            return context.Reporte
                .Where(reporte =>
                    reporte.Estado == (sbyte)EstadoReporte.Pendiente ||
                    reporte.Estado == (sbyte)EstadoReporte.Reabierto)
                .Include(reporte => reporte.IdCuentaNavigation)
                .Include(reporte => reporte.IdLugarNavigation)
                .Include(reporte => reporte.IdTipoProblemaNavigation)
                .OrderByDescending(reporte => reporte.Urgencia)
                .ThenBy(reporte => reporte.FechaCreacion)
                .ToListAsync();
        }

        public async Task<bool> ResolverAsync(int idReporte, sbyte estadoAnterior, int idAutor)
        {
            var reporte = await context.Reporte.SingleOrDefaultAsync(r =>
                r.Id == idReporte && r.Estado == estadoAnterior);

            if (reporte is null)
                return false;

            var ahora = DateTime.UtcNow;
            reporte.Estado = (sbyte)EstadoReporte.Resuelto;
            reporte.FechaResolucionActual = ahora;

            reporte.Historialreporte.Add(new Historialreporte
            {
                TipoEvento = (sbyte)TipoEvento.Resolucion,
                FechaEvento = ahora,
                IdCuentaAutor = idAutor,
                ValorAnterior = ((EstadoReporte)estadoAnterior).ToString(),
                ValorNuevo = nameof(EstadoReporte.Resuelto)
            });

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReabrirAsync(int idReporte, int idCuenta)
        {
            var reporte = await context.Reporte.SingleOrDefaultAsync(r =>
                r.Id == idReporte &&
                r.IdCuenta == idCuenta &&
                r.Estado == (sbyte)EstadoReporte.Resuelto &&
                r.IdCuentaNavigation.Activo == 1 &&
                r.IdCuentaNavigation.DebeCambiarPassword == 0);

            if (reporte is null)
                return false;

            var ahora = DateTime.UtcNow;
            reporte.Estado = (sbyte)EstadoReporte.Reabierto;
            reporte.FechaReaperturaActual = ahora;

            reporte.Historialreporte.Add(new Historialreporte
            {
                TipoEvento = (sbyte)TipoEvento.Reapertura,
                FechaEvento = ahora,
                IdCuentaAutor = idCuenta,
                ValorAnterior = nameof(EstadoReporte.Resuelto),
                ValorNuevo = nameof(EstadoReporte.Reabierto)
            });

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CerrarAsync(int idReporte, int idCuenta)
        {
            var reporte = await context.Reporte.SingleOrDefaultAsync(r =>
                r.Id == idReporte &&
                r.IdCuenta == idCuenta &&
                r.Estado == (sbyte)EstadoReporte.Resuelto &&
                r.IdCuentaNavigation.Activo == 1 &&
                r.IdCuentaNavigation.DebeCambiarPassword == 0);

            if (reporte is null)
                return false;

            var ahora = DateTime.UtcNow;
            reporte.Estado = (sbyte)EstadoReporte.Cerrado;
            reporte.FechaCierreActual = ahora;

            reporte.Historialreporte.Add(new Historialreporte
            {
                TipoEvento = (sbyte)TipoEvento.Cierre,
                FechaEvento = ahora,
                IdCuentaAutor = idCuenta,
                ValorAnterior = nameof(EstadoReporte.Resuelto),
                ValorNuevo = nameof(EstadoReporte.Cerrado)
            });

            await context.SaveChangesAsync();
            return true;
        }

        public Task<List<Reporte>> ListarPorCuentaAsync(int idCuenta, EstadoReporte? estado)
        {
            var consulta = context.Reporte
                .Where(reporte => reporte.IdCuenta == idCuenta &&
                                  reporte.IdCuentaNavigation.Activo == 1 &&
                                  reporte.IdCuentaNavigation.DebeCambiarPassword == 0);

            if (estado.HasValue)
                consulta = consulta.Where(reporte => reporte.Estado == (sbyte)estado.Value);

            return consulta
                .Include(reporte => reporte.IdLugarNavigation)
                .Include(reporte => reporte.IdTipoProblemaNavigation)
                .OrderByDescending(reporte => reporte.FechaCreacion)
                .ToListAsync();
        }

        public Task<List<ReporteMensualDTO>> ListarAgregadoMensualAsync(int anio, int mes)
        {
            return context.Reporte
                .Where(r => r.FechaCreacion.Year == anio &&
                            r.FechaCreacion.Month == mes)
                .GroupBy(r => new
                {
                    r.IdTipoProblema,
                    r.IdTipoProblemaNavigation.Nombre
                })
                .Select(grupo => new ReporteMensualDTO
                {
                    IdTipoProblema = grupo.Key.IdTipoProblema,
                    TipoProblema = grupo.Key.Nombre,
                    Total = grupo.Count()
                })
                .OrderBy(resultado => resultado.TipoProblema)
                .ToListAsync();
        }

        public async Task<bool> CambiarUrgenciaAsync(int idReporte, Urgencia urgenciaNueva, int idAutor)
        {
            var reporte = await GetByIdAsync(idReporte);

            if (reporte is null)
                return false;

            var urgenciaAnterior = (Urgencia)reporte.Urgencia;

            if (urgenciaAnterior == urgenciaNueva)
                return true;

            reporte.Urgencia = (sbyte)urgenciaNueva;

            reporte.Historialreporte.Add(new Historialreporte
            {
                TipoEvento = (sbyte)TipoEvento.CambioUrgencia,
                FechaEvento = DateTime.UtcNow,
                IdCuentaAutor = idAutor,
                ValorAnterior = urgenciaAnterior.ToString(),
                ValorNuevo = urgenciaNueva.ToString()
            });

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<Comentario> AgregarComentarioAsync(Comentario comentario)
        {
            context.Comentario.Add(comentario);
            await context.SaveChangesAsync();

            return comentario;
        }

        public Task<Reporte?> ObtenerDetalleAsync(int idReporte, int? idDepartamento)
        {
            var consulta = context.Reporte
                .Where(r => r.Id == idReporte);

            if (idDepartamento.HasValue)
                consulta = consulta.Where(r => r.IdCuenta == idDepartamento.Value);

            return consulta
                .Include(r => r.IdCuentaNavigation)
                .Include(r => r.IdLugarNavigation)
                .Include(r => r.IdTipoProblemaNavigation)
                .Include(r => r.Comentario)
                    .ThenInclude(c => c.IdCuentaAutorNavigation)
                .Include(r => r.Historialreporte)
                    .ThenInclude(h => h.IdCuentaAutorNavigation)
                .SingleOrDefaultAsync();
        }

        public Task<int> ContarAbiertosPorCuentaAsync(int idCuenta)
        {
            return context.Reporte.CountAsync(r =>
                r.IdCuenta == idCuenta &&
                (r.Estado == (sbyte)EstadoReporte.Pendiente ||
                 r.Estado == (sbyte)EstadoReporte.Resuelto ||
                 r.Estado == (sbyte)EstadoReporte.Reabierto));
        }
    }
}
