using SistemaReportes_API.Models;
using SIstemaReportes_Core;
using SIstemaReportes_Core.DTOs;
using System.Runtime.CompilerServices;
namespace SistemaReportes_API.Mappers
{
    public static class DepartamentoMapper
    {
        public static DepartamentoDTO ToDTO(this Cuenta cuenta)
        {
            return new DepartamentoDTO
            {
                Id = cuenta.Id,
                Identificador = cuenta.Identificador,
                Activo = cuenta.Activo == 1
            };
        }

       
    }
}
