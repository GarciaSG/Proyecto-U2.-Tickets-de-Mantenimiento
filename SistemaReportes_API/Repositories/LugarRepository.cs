using Microsoft.EntityFrameworkCore;
using SistemaReportes_API.Data;
using SistemaReportes_API.Models;

namespace SistemaReportes_API.Repositories
{
    public class LugarRepository : GenericRepository<Lugar>
    {
        public LugarRepository(Data.SistemareportesmantenimientoContext context): base(context)
        {
        }

        public Lugar? GetByNombre(string nombre)
        {
            return context.Lugar.SingleOrDefault(x => x.Nombre == nombre);
        }

        public Task<List<Lugar>> ListarAsync(bool incluirInactivos)
        {
            return context.Lugar
                .Where(lugar => incluirInactivos || lugar.Activo == 1)
                .OrderBy(lugar => lugar.Nombre)
                .ToListAsync();
        }
    }
}
