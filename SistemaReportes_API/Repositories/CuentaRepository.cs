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
    }
}
