using SistemaReportes_API.Models;
using SIstemaReportes_Core.DTOs;

namespace SistemaReportes_API.Mappers
{
    public static class LugarMapper
    {
        public static LugarDTO ToDTO(this Lugar lugar)
        {
            return new LugarDTO
            {
                Id = lugar.Id,
                Nombre = lugar.Nombre,
                Activo = lugar.Activo == 1
            };
        }
    }
}
