using Microsoft.EntityFrameworkCore;
using SistemaReportes_API.Data;
using SistemaReportes_API.Models;

namespace SistemaReportes_API.Repositories
{
    public class TipoProblemaRepository : GenericRepository<Tipoproblema>
    {
        public TipoProblemaRepository(Data.SistemareportesmantenimientoContext context): base(context)
        {
            
        }
        public Tipoproblema? GetByNombre(string nombre)
        {
            return context.Tipoproblema.SingleOrDefault(x => x.Nombre == nombre);
        }

        public Task<List<Tipoproblema>> ListarAsync(bool incluirInactivos)
        {
            var tipos = context.Tipoproblema
                .OrderBy(tipo => tipo.Nombre);

            if (incluirInactivos)
                return tipos.ToListAsync();

            return tipos.Where(tipo => tipo.Activo == 1).ToListAsync();
        }
    }
}
