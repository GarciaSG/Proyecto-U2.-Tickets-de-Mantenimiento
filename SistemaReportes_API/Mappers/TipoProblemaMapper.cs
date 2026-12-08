using SistemaReportes_API.Models;
using SIstemaReportes_Core.DTOs;

namespace SistemaReportes_API.Mappers
{
    public static class TipoProblemaMapper
    {
        public static TipoProblemaDTO ToDTO(this Tipoproblema tipo)
        {
            return new TipoProblemaDTO
            {
                Id = tipo.Id,
                Nombre = tipo.Nombre,
                Activo = tipo.Activo == 1
            };
        }
    }
}
