using SistemaReportes_API.Models;
using SistemaReportes_API.Repositories;
using SIstemaReportes_Core.DTOs;

namespace SistemaReportes_API.Services
{
    public class LugarService
    {
        private readonly LugarRepository repository;

        public LugarService(LugarRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Lugar?> CreateAsync(CreateLugarDTO dto)
        {
            var nombre = dto.Nombre.Trim();

            if (repository.GetByNombre(nombre) is not null)
                return null;

            return await repository.AddAsync(new Lugar
            {
                Nombre = nombre,
                Activo = 1
            });
        }

        public async Task<(Lugar? Lugar, string? Error)> UpdateAsync(int id, CreateLugarDTO dto)
        {
            var lugar = await repository.GetByIdAsync(id);

            if (lugar is null)
                return (null, "No se encontró el lugar.");

            var nombre = dto.Nombre.Trim();
            var existente = repository.GetByNombre(nombre);

            if (existente is not null && existente.Id != id)
                return (null, "Ya existe un lugar con ese nombre.");

            lugar.Nombre = nombre;
            await repository.UpdateAsync(lugar);

            return (lugar, null);
        }

        public async Task<Lugar?> CambiarActivoAsync(int id, bool activo)
        {
            var lugar = await repository.GetByIdAsync(id);

            if (lugar is null)
                return null;

            lugar.Activo = activo ? (byte)1 : (byte)0;
            await repository.UpdateAsync(lugar);

            return lugar;
        }

        public Task<List<Lugar>> ListarAsync(bool incluirInactivos)
        {
            return repository.ListarAsync(incluirInactivos);
        }
    }
}
