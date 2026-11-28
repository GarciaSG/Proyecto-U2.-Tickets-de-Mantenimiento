using SistemaReportes_API.Data;
using SistemaReportes_API.Models;

namespace SistemaReportes_API.Repositories
{
    public class LugarRepository : GenericRepository<Lugar>
    {
        public LugarRepository(SistemareportesmantenimientoContext context): base(context)
        {
        }

        public Lugar? GetByNombre(string nombre)
        {
            return context.Lugar.SingleOrDefault(x => x.Nombre == nombre);
        }
    }
}
