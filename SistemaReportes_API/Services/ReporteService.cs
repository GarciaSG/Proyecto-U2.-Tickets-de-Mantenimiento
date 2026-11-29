using SistemaReportes_API.Models;
using SistemaReportes_API.Repositories;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;

namespace SistemaReportes_API.Services
{
    public class ReporteService
    {
        private readonly ReporteRepository reporteRepository;
        private readonly CuentaRepository cuentaRepository;
        private readonly LugarRepository lugarRepository;
        private readonly TipoProblemaRepository tipoProblemaRepository;

        public ReporteService(ReporteRepository reporteRepository, CuentaRepository cuentaRepository, LugarRepository lugarRepository, TipoProblemaRepository tipoProblemaRepository)
        {
            this.reporteRepository = reporteRepository;
            this.cuentaRepository = cuentaRepository;
            this.lugarRepository = lugarRepository;
            this.tipoProblemaRepository = tipoProblemaRepository;
        }

        public async Task<(Reporte? Reporte, string? Error)> CreateAsync(int idCuenta, CreateReporteDTO dto)
        {
            var cuenta = await cuentaRepository.GetByIdAsync(idCuenta);

            if (cuenta is null || cuenta.Activo != 1 || cuenta.TipoCuenta != (sbyte)TipoCuenta.Departamento || cuenta.DebeCambiarPassword == 1)
                return (null, "La cuenta no puede crear reportes.");

            var lugar = await lugarRepository.GetByIdAsync(dto.IdLugar);
            if (lugar is null || lugar.Activo != 1)
                return (null, "Selecciona un lugar activo.");

            var tipo = await tipoProblemaRepository.GetByIdAsync(dto.IdTipoProblema);
            if (tipo is null || tipo.Activo != 1)
                return (null, "Selecciona un tipo de problema activo.");

            var ahora = DateTime.UtcNow;

            var reporte = new Reporte
            {
                Descripcion = dto.Descripcion.Trim(),
                IdTipoProblema = dto.IdTipoProblema,
                IdLugar = dto.IdLugar,
                IdCuenta = idCuenta,
                Estado = (sbyte)EstadoReporte.Pendiente,
                Urgencia = (sbyte)dto.Urgencia,
                FechaCreacion = ahora
            };

            reporte.Historialreporte.Add(new Historialreporte
            {
                TipoEvento = (sbyte)TipoEvento.Creacion,
                FechaEvento = ahora,
                IdCuentaAutor = idCuenta
            });

            return (await reporteRepository.AddAsync(reporte), null);
        }

        public Task<List<Reporte>> ListarPendientesAsync()
        {
            return reporteRepository.ListarPendientesAsync();
        }

        public async Task<bool> ResolverAsync(int idReporte, int idAutor)
        {
            var reporte = await reporteRepository.GetByIdAsync(idReporte);

            if (reporte is null)
                return false;

            var estado = (EstadoReporte)reporte.Estado;

            if (estado != EstadoReporte.Pendiente && estado != EstadoReporte.Reabierto)
                return false;

            return await reporteRepository.ResolverAsync(idReporte, reporte.Estado, idAutor);
        }

        public Task<bool> ReabrirAsync(int idReporte, int idCuenta)
        {
            return reporteRepository.ReabrirAsync(idReporte, idCuenta);
        }

        public Task<bool> CerrarAsync(int idReporte, int idCuenta)
        {
            return reporteRepository.CerrarAsync(idReporte, idCuenta);
        }

        public Task<List<Reporte>> ListarPorCuentaAsync(int idCuenta, EstadoReporte? estado)
        {
            return reporteRepository.ListarPorCuentaAsync(idCuenta, estado);
        }

        public Task<List<ReporteMensualDTO>> ListarAgregadoMensualAsync(int anio, int mes)
        {
            return reporteRepository.ListarAgregadoMensualAsync(anio, mes);
        }

        public Task<bool> CambiarUrgenciaAsync(int idReporte, Urgencia urgenciaNueva, int idAutor)
        {
            return reporteRepository.CambiarUrgenciaAsync(idReporte, urgenciaNueva, idAutor);
        }

        public async Task<Comentario?> AgregarComentarioAsync(int idReporte, int idAutor, CreateComentarioDTO dto)
        {
            var autor = await cuentaRepository.GetByIdAsync(idAutor);

            if (autor is null || autor.Activo != 1 || autor.DebeCambiarPassword == 1)
                return null;

            var reporte = await reporteRepository.GetByIdAsync(idReporte);

            if (reporte is null)
                return null;

            var esMantenimiento = autor.TipoCuenta == (sbyte)TipoCuenta.Mantenimiento;
            var esDepartamentoAutor = autor.TipoCuenta == (sbyte)TipoCuenta.Departamento
                && reporte.IdCuenta == idAutor;

            if (!esMantenimiento && !esDepartamentoAutor)
                return null;

            return await reporteRepository.AgregarComentarioAsync(new Comentario
            {
                IdReporte = idReporte,
                IdCuentaAutor = idAutor,
                Texto = dto.Texto.Trim(),
                FechaComentario = DateTime.UtcNow
            });
        }

        public async Task<Reporte?> ObtenerDetalleAsync(int idReporte, int idCuenta)
        {
            var cuenta = await cuentaRepository.GetByIdAsync(idCuenta);

            if (cuenta is null || cuenta.Activo != 1 || cuenta.DebeCambiarPassword == 1)
                return null;

            if (cuenta.TipoCuenta == (sbyte)TipoCuenta.Mantenimiento)
                return await reporteRepository.ObtenerDetalleAsync(idReporte, null);

            if (cuenta.TipoCuenta == (sbyte)TipoCuenta.Departamento)
                return await reporteRepository.ObtenerDetalleAsync(idReporte, idCuenta);

            return null;
        }
    }

}
