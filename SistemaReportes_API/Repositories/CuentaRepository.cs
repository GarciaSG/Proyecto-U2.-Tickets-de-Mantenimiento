using Microsoft.EntityFrameworkCore;
using SistemaReportes_API.Data;
using SistemaReportes_API.Models;

namespace SistemaReportes_API.Repositories
{
    public class CuentaRepository: GenericRepository<Cuenta>
    {

        public CuentaRepository(SistemareportesmantenimientoContext context) : base(context)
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
    }
}
