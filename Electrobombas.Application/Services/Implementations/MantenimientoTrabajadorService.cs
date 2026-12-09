using Electrobombas.Application.Cores.Exceptions;
using Electrobombas.Application.Dtos.Mantenimientos;
using Electrobombas.Application.Dtos.Mantenimientos.Extensions;
using Electrobombas.Application.Dtos.MantenimientoTrabajadores;
using Electrobombas.Application.Dtos.MantenimientoTrabajadores.Extensions;
using Electrobombas.Domain.Models;
using Electrobombas.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Electrobombas.Application.Services.Implementations
{
    public class MantenimientoTrabajadorService : IMantenimientoTrabajadorService
    {
        public readonly IMantenimientoTrabajadorRepository _mantenimientoTrabajadorRepository;

        public MantenimientoTrabajadorService(IMantenimientoTrabajadorRepository mantenimientoTrabajadorRepository)
        {
            _mantenimientoTrabajadorRepository = mantenimientoTrabajadorRepository;
        }
        public async Task<MantenimientoTrabajadorDto> CreateAsync(MantenimientoTrabajadorSaveDto saveDto)
        {
            MantenimientoTrabajador mantenimientoTrabajador = saveDto.ToEntidad();
            mantenimientoTrabajador.FechaCreacion = DateTime.UtcNow;
            mantenimientoTrabajador.Estado = true;

            await _mantenimientoTrabajadorRepository.SaveAsync(mantenimientoTrabajador);
            return mantenimientoTrabajador.ToDto();
        }

        public async Task<List<MantenimientoTrabajadorDto>> CreateListAsync(List<MantenimientoTrabajadorSaveDto> saveDto)
        {
            List<MantenimientoTrabajador> mantenimientoTrabajadorList = saveDto.ToEntidadList();
            List<MantenimientoTrabajadorDto> mantenimientoTrabajadorDtoList = [];

            foreach(var item in mantenimientoTrabajadorList)
            {
                item.FechaCreacion = DateTime.UtcNow;
                item.Estado = true;

                await _mantenimientoTrabajadorRepository.SaveAsync(item);
                mantenimientoTrabajadorDtoList.Add(item.ToDto());
            }

            return mantenimientoTrabajadorDtoList;
        }

        public async Task<MantenimientoTrabajadorDto> DisabledAsync(int id)
        {
            MantenimientoTrabajador? mantenimientoTrabajador = await _mantenimientoTrabajadorRepository.FindByIdAsync(id);
            if (mantenimientoTrabajador is null) throw MantenimientoNotFound(id);

            mantenimientoTrabajador.Estado = !mantenimientoTrabajador.Estado;
            mantenimientoTrabajador.FechaActualizacion = DateTime.UtcNow;

            await _mantenimientoTrabajadorRepository.SaveAsync(mantenimientoTrabajador);
            return mantenimientoTrabajador.ToDto();
        }

        public async Task<MantenimientoTrabajadorDto> EditAsync(int id, MantenimientoTrabajadorSaveDto saveDto)
        {
            MantenimientoTrabajador? mantenimientoTrabajador = await _mantenimientoTrabajadorRepository.FindByIdAsync(id);
            if (mantenimientoTrabajador is null) throw MantenimientoNotFound(id);

            mantenimientoTrabajador.ApplyFrom(saveDto);
            mantenimientoTrabajador.FechaActualizacion = DateTime.UtcNow;

            await _mantenimientoTrabajadorRepository.SaveAsync(mantenimientoTrabajador);
            return mantenimientoTrabajador.ToDto();
        }

        public async Task<IReadOnlyList<MantenimientoTrabajadorDto>> FindAllAsync()
        {
            List<Expression<Func<MantenimientoTrabajador, object>>> includes = new List<Expression<Func<MantenimientoTrabajador, object>>>()
            {
                t => t.Mantenimiento
            };
            IReadOnlyList<MantenimientoTrabajador> mantenimientos = await _mantenimientoTrabajadorRepository.FindAllAsync(includes: includes);

            return mantenimientos.ToDtoList();
        }

        public async Task<MantenimientoTrabajadorDto> FindByIdAsync(int id)
        {
            MantenimientoTrabajador? mantenimientoTrabajador = await _mantenimientoTrabajadorRepository.FindByIdAsync(id);
            if (mantenimientoTrabajador is null) throw MantenimientoNotFound(id);

            return mantenimientoTrabajador.ToDto();
        }

        public async Task ReplaceAllByMantenimientoAsync(int idMantenimiento, IReadOnlyList<int> idsTrabajadores)
        {
            // 1. Obtener todos los registros existentes, activos e inactivos
            IReadOnlyList<MantenimientoTrabajador> existentes =
                await _mantenimientoTrabajadorRepository.FindAllAsync(
                    predicate: x => x.IdMantenimiento == idMantenimiento
                );

            // 2. Convertir los IDs recibidos en un HashSet para búsquedas rápidas
            HashSet<int> nuevosIds = idsTrabajadores.ToHashSet();

            // 3. Identificar los trabajadores existentes
            HashSet<int> existentesIds = existentes
                .Select(x => x.IdTrabajador ?? 0)
                .ToHashSet();

            // 4. Desactivar los que ya no están seleccionados
            foreach (var item in existentes.Where(x =>
                x.Estado && !nuevosIds.Contains(x.IdTrabajador ?? 0)))
            {
                await DisabledAsync(item.Id);
            }

            // 5. Reactivar los que existen pero estaban desactivados
            foreach (var item in existentes.Where(x =>
                !x.Estado && nuevosIds.Contains(x.IdTrabajador ?? 0)))
            {
                await DisabledAsync(item.Id);
            }

            // 6. Insertar únicamente los que nunca han existido
            foreach (var idTrabajador in nuevosIds.Except(existentesIds))
            {
                MantenimientoTrabajador nuevo = new()
                {
                    IdMantenimiento = idMantenimiento,
                    IdTrabajador = idTrabajador,
                    FechaCreacion = DateTime.UtcNow,
                    Estado = true,
                };

                await _mantenimientoTrabajadorRepository.SaveAsync(nuevo);
            }

            //IReadOnlyList<MantenimientoTrabajador> existentes = await _mantenimientoTrabajadorRepository.FindAllAsync(predicate: x => x.IdMantenimiento == idMantenimiento);

            //foreach (var item in existentes)
            //{
            //    //await _mantenimientoTrabajadorRepository.DeleteAsync(item);
            //    await DisabledAsync(item.Id);
            //}

            //foreach (var idTrabajador in idsTrabajadores)
            //{
            //    MantenimientoTrabajador nuevo = new MantenimientoTrabajador
            //    {
            //        IdMantenimiento = idMantenimiento,
            //        IdTrabajador = idTrabajador,
            //        FechaCreacion = DateTime.UtcNow,
            //        Estado = true,
            //    };
            //    await _mantenimientoTrabajadorRepository.SaveAsync(nuevo);
            //}
        }

        private NotFoundCoreException MantenimientoNotFound(int id)
        {
            return new NotFoundCoreException("MantenimientoTrabajador no encontrado para el id: " + id);
        }
    }
}
