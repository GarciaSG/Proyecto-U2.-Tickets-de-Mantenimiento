using SistemaReportes_API.Data;
using SistemaReportes_API.Models;

namespace SistemaReportes_API.Repositories
{
    public class RefreshTokenRepository : GenericRepository<Refreshtoken>
    {

        public RefreshTokenRepository(Data.SistemareportesmantenimientoContext context) :base(context)
        {
        }

        public Refreshtoken? GetByToken(string token)
        {
            return context.Refreshtoken.SingleOrDefault(x => x.TokenHash == token);
        }
    }
}
