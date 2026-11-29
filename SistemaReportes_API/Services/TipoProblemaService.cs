using SistemaReportes_API.Models;
using SistemaReportes_API.Repositories;
using SIstemaReportes_Core.DTOs;

namespace SistemaReportes_API.Services
{
    public class TipoProblemaService
    {
        private readonly TipoProblemaRepository repository;

        public TipoProblemaService(TipoProblemaRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Tipoproblema?> CreateAsync(CreateTipoProblemaDTO dto)
        {
            var nombre = dto.Nombre.Trim();

            if (repository.GetByNombre(nombre) is not null)
                return null;

            return await repository.AddAsync(new Tipoproblema
            {
                Nombre = nombre,
                Activo = 1
            });
        }

        public async Task<(Tipoproblema? Tipo, string? Error)> UpdateAsync(int id, CreateTipoProblemaDTO dto)
        {
            var tipo = await repository.GetByIdAsync(id);

            if (tipo is null)
                return (null, "No se encontró el tipo de problema.");

            var nombre = dto.Nombre.Trim();
            var existente = repository.GetByNombre(nombre);

            if (existente is not null && existente.Id != id)
                return (null, "Ya existe un tipo de problema con ese nombre.");

            tipo.Nombre = nombre;
            await repository.UpdateAsync(tipo);

            return (tipo, null);
        }

        public async Task<Tipoproblema?> CambiarActivoAsync(int id, bool activo)
        {
            var tipo = await repository.GetByIdAsync(id);

            if (tipo is null)
                return null;

            tipo.Activo = activo ? (byte)1 : (byte)0;
            await repository.UpdateAsync(tipo);

            return tipo;
        }

        public Task<List<Tipoproblema>> ListarAsync(bool incluirInactivos)
        {
            return repository.ListarAsync(incluirInactivos);
        }
    }
}