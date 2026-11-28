using Microsoft.EntityFrameworkCore;
using SistemaReportes_API.Models;
using SistemaReportes_API.Repositories;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;

namespace SistemaReportes_API.Services
{
    public class DepartamentoService
    {
        private readonly CuentaRepository repository;

        public DepartamentoService(CuentaRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Cuenta?> CreateAsync(CreateDepartamentoDTO dto)
        {
            var identificador = dto.Identificador.Trim();

            var existe = await repository.BuscarPorIdentificadorAsync(identificador);
            if (existe is not null)
                return null;

            var cuenta = new Cuenta
            {
                Identificador = dto.Identificador.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                TipoCuenta = (sbyte)TipoCuenta.Departamento,
                Activo = 1,
                DebeCambiarPassword = 1
            };

                return await repository.AddAsync(cuenta);
        }

        public async Task<bool> RestabelcerPasswordAsync(int id, RestablecerPasswordDTO dto)
        {
            var cuenta = await repository.GetByIdAsync(id);

            if (cuenta is null || cuenta.TipoCuenta != (sbyte)TipoCuenta.Departamento)
                return false;

            cuenta.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordTemporal);
            cuenta.DebeCambiarPassword = 1;

            await repository.UpdateAsync(cuenta);
            return true;
            
        }



    }
}
