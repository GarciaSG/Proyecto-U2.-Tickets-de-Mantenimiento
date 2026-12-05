using Microsoft.EntityFrameworkCore;
using SistemaReportes_API.Data;
using SistemaReportes_API.Models;
using SIstemaReportes_Core.Common.Enumms;

namespace SistemaReportes_API.Repositories
{
    public class CuentaRepository: GenericRepository<Cuenta>
    {

        public CuentaRepository(Data.SistemareportesmantenimientoContext context) : base(context)
        {
        }

        public Task<Cuenta?> BuscarPorIdentificadorAsync(string identificador)
        {
            return dbSet.SingleOrDefaultAsync(x => x.Identificador == identificador);
        }

        public async Task<bool> CambiarPasswordTemporalAsync(int id, string hashTemporal, string hashNuevo)
        {
            var filas = await dbSet
                .Where(c => c.Id == id &&
                            c.Activo == 1 &&
                            c.DebeCambiarPassword == 1 &&
                            c.PasswordHash == hashTemporal).ExecuteUpdateAsync(cambios => cambios
                            .SetProperty(c => c.PasswordHash, hashNuevo)
                            .SetProperty(c => c.DebeCambiarPassword, (byte)0));

            return filas == 1;
        }

        public async Task GuardarRestablecimientoAsync(Cuenta cuenta)
        {
            var tokens = await context.Refreshtoken
                .Where(t => t.IdCuenta == cuenta.Id && t.Revocado == 0)
                .ToListAsync();

            foreach (var token in tokens)
                token.Revocado = 1;

            await context.SaveChangesAsync();
        }

        public Task<List<Cuenta>> ListarDepartamentosAsync()
        {
            return context.Cuenta
                .Where(cuenta => cuenta.TipoCuenta == (sbyte)TipoCuenta.Departamento)
                .OrderBy(cuenta => cuenta.Identificador)
                .ToListAsync();
        }
    }
}
