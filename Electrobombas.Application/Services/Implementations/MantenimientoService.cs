using Electrobombas.Application.Cores.Dtos;
using Electrobombas.Application.Cores.Exceptions;
using Electrobombas.Application.Cores.Extensions;
using Electrobombas.Application.Dtos.CambioEquipos;
using Electrobombas.Application.Dtos.CambioEquipos.Extensions;
using Electrobombas.Application.Dtos.Mantenimientos;
using Electrobombas.Application.Dtos.Mantenimientos.Extensions;
using Electrobombas.Application.Dtos.MantenimientoTrabajadores.Extensions;
using Electrobombas.Application.Dtos.MedicionMantenimientos.Extensions;
using Electrobombas.Domain.Cores.Models;
using Electrobombas.Domain.Models;
using Electrobombas.Domain.Repositories;
using Electrobombas.Infraestructure.Cores.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Electrobombas.Application.Services.Implementations
{
    public class MantenimientoService : IMantenimientoService
    {
        private readonly IMantenimientoRepository _mantenimientoRepository;
        private readonly IMedicionMantenimientoService _medicionMantenimientoService;
        private readonly ICambioEquipoService _cambioEquipoService;
        private readonly IMantenimientoTrabajadorService _mantenimientoTrabajadorService;
        private readonly ApplicationDbContext _dbContext;

        public MantenimientoService(IMantenimientoRepository mantenimientoRepository,
                                    IMedicionMantenimientoService medicionMantenimientoService,
                                    ICambioEquipoService cambioEquipoService,
                                    IMantenimientoTrabajadorService mantenimientoTrabajadorService,
                                    ApplicationDbContext dbContext)
        {
            _mantenimientoRepository = mantenimientoRepository;
            _medicionMantenimientoService = medicionMantenimientoService;
            _cambioEquipoService = cambioEquipoService;
            _mantenimientoTrabajadorService = mantenimientoTrabajadorService;
            _dbContext = dbContext;
        }
        public async Task<MantenimientoDto> CreateAsync(MantenimientoSaveDto saveDto)
        {
            Mantenimiento mantenimiento = saveDto.ToMantenimiento();
            mantenimiento.FechaCreacion = DateTime.UtcNow;
            mantenimiento.Estado = true;

            await _mantenimientoRepository.SaveAsync(mantenimiento);
            return mantenimiento.ToDto();
        }

        public async Task<MantenimientoDto> CreateCompletoAsync(MantenimientoSaveDto saveDto)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                Mantenimiento mantenimiento = saveDto.ToMantenimiento();
                mantenimiento.FechaCreacion = DateTime.UtcNow;
                mantenimiento.Estado = true;
                await _mantenimientoRepository.SaveAsync(mantenimiento);

                saveDto.MedicionMantenimientoSave.IdMantenimiento = mantenimiento.Id;
                await _medicionMantenimientoService.CreateAsync(saveDto.MedicionMantenimientoSave);

                if(saveDto.CambioMotor == true)
                {
                    saveDto.CambioEquipoMotorSave.IdMantenimiento = mantenimiento.Id;
                    await _cambioEquipoService.CreateAsync(saveDto.CambioEquipoMotorSave);
                }

                if (saveDto.CambioBomba == true)
                {
                    saveDto.CambioEquipoBombaSave.IdMantenimiento = mantenimiento.Id;
                    await _cambioEquipoService.CreateAsync(saveDto.CambioEquipoBombaSave);
                }

                foreach(var item in saveDto.MantenimientoTrabajadoresSave)
                {
                    item.IdMantenimiento = mantenimiento.Id;
                    await _mantenimientoTrabajadorService.CreateAsync(item);
                }

                await transaction.CommitAsync();
                return mantenimiento.ToDto();
            } catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<MantenimientoDto> DisabledAsync(int id)
        {
            Mantenimiento? mantenimiento = await _mantenimientoRepository.FindByIdAsync(id);
            if (mantenimiento is null) throw MantenimientoNotFound(id);

            mantenimiento.Estado = !mantenimiento.Estado;

            await _mantenimientoRepository.SaveAsync(mantenimiento);
            return mantenimiento.ToDto();
        }

        public async Task<MantenimientoDto> EditAsync(int id, MantenimientoSaveDto saveDto)
        {
            Mantenimiento? mantenimiento = await _mantenimientoRepository.FindByIdAsync(id);
            if (mantenimiento is null) throw MantenimientoNotFound(id);

            mantenimiento.ApplyFrom(saveDto);
            mantenimiento.FechaActualizacion = DateTime.UtcNow;

            await _mantenimientoRepository.SaveAsync(mantenimiento);
            return mantenimiento.ToDto();
        }

        public async Task<MantenimientoCompletoDto> EditCompletoAsync(int id, MantenimientoCompletoSaveDto saveDto)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                Mantenimiento? mantenimiento = await _mantenimientoRepository.FindByIdAsync(id);
                if (mantenimiento is null) throw MantenimientoNotFound(id);

                mantenimiento.ApplyFrom(saveDto);
                mantenimiento.FechaActualizacion = DateTime.UtcNow;
                await _mantenimientoRepository.SaveAsync(mantenimiento);

                // Medición: siempre existe, siempre es Edit.
                saveDto.MedicionMantenimientoSave!.IdMantenimiento = id;
                await _medicionMantenimientoService.EditAsync(saveDto.IdMedicionMantenimiento ?? 0, saveDto.MedicionMantenimientoSave);

                // Cambio de equipo: create / edit / eliminar según el caso.
                await ProcesarCambioEquipoAsync(
                    mantenimiento.Id,
                    saveDto.CambioMotor ?? false,
                    saveDto.IdCambioEquipoMotor,
                    saveDto.CambioEquipoMotorSave);

                await ProcesarCambioEquipoAsync(
                    mantenimiento.Id,
                    saveDto.CambioBomba ?? false,
                    saveDto.IdCambioEquipoBomba,
                    saveDto.CambioEquipoBombaSave);

                // Trabajadores: reemplazo completo, como ya habíamos visto.
                await _mantenimientoTrabajadorService.ReplaceAllByMantenimientoAsync(
                    mantenimiento.Id, saveDto.IdTrabajadores);

                await transaction.CommitAsync();
                return mantenimiento.ToCompletoDto();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task ProcesarCambioEquipoAsync(int idMantenimiento, bool activo, int? idExistente, CambioEquipoSaveDto? saveDto)
        {
            if (!activo)
            {
                if (idExistente.HasValue)
                {
                    // Decisión pendiente: ¿borrar o desactivar?
                    await _cambioEquipoService.DisabledAsync(idExistente.Value);
                    // o: await _cambioEquipoService.DisabledAsync(idExistente.Value);
                }
                return;
            }

            saveDto!.IdMantenimiento = idMantenimiento;

            if (idExistente.HasValue)
            {
                // OJO: acá deberías validar que idExistente realmente
                // pertenece a idMantenimiento antes de editar — ver punto 3.
                await _cambioEquipoService.EditAsync(idExistente.Value, saveDto);
            }
            else
            {
                await _cambioEquipoService.CreateAsync(saveDto);
            }
        }

        public async Task<IReadOnlyList<MantenimientoDto>> FindAllAsync()
        {
            List<Expression<Func<Mantenimiento, object>>> includes = new List<Expression<Func<Mantenimiento, object>>>()
            {
                t => t.TipoMantenimiento,
                t => t.Pozo,
                t => t.MantenimientoTrabajadores
            };
            IReadOnlyList<Mantenimiento> mantenimientos = await _mantenimientoRepository.FindAllAsync(includes: includes);

            return mantenimientos.ToDtoList();
        }

        public async Task<PageResponse<MantenimientoDto>> FindAllPaginatedAsync(PageRequest<MantenimientoFilterDto> request)
        {
            var filter = request.Filter ?? new MantenimientoFilterDto();
            var paging = new Paging() { PageNumber = request.Page, PageSize = request.PerPage };

            Func<IQueryable<Mantenimiento>, IOrderedQueryable<Mantenimiento>> orderBy =
                query => query.OrderByDescending(x => x.Fecha);

            Expression<Func<Mantenimiento, bool>> predicate = x =>
                (!filter.IdPozo.HasValue || x.IdPozo == filter.IdPozo)
                && (!filter.IdTipoMantenimiento.HasValue || x.IdTipoMantenimiento == filter.IdTipoMantenimiento)
                && (!filter.Estado.HasValue || x.Estado == filter.Estado);

            List<Expression<Func<Mantenimiento, object>>> includes = new List<Expression<Func<Mantenimiento, object>>>()
            {
                t => t.TipoMantenimiento,
                t => t.Pozo.Ubicacion,
                t => t.MantenimientoTrabajadores
            };

            var response = await _mantenimientoRepository.FindAllPaginatedAsync(paging: paging, predicate: predicate, includes: includes, orderBy: orderBy);

            return response.ToPageResponse(m => m.ToDto());
        }

        public async Task<MantenimientoDto> FindByIdAsync(int id)
        {
            Expression<Func<Mantenimiento, bool>> predicate = x => (x.Id == id);
            List<Expression<Func<Mantenimiento, object>>> includes = new List<Expression<Func<Mantenimiento, object>>>()
            {
                t => t.TipoMantenimiento,
                t => t.Pozo,
                t => t.MantenimientoTrabajadores,
                t => t.MedicionMantenimiento
            };
            Mantenimiento? mantenimiento = await _mantenimientoRepository.FindByIdAsync(predicate, includes: includes);
            if (mantenimiento is null) throw MantenimientoNotFound(id);

            return mantenimiento.ToDto();
        }

        public async Task<MantenimientoCompletoDto> FindByIdCompletoAsync(int id)
        {
            Expression<Func<Mantenimiento, bool>> predicate = x => (x.Id == id);
            //List<Expression<Func<Mantenimiento, object>>> includes = new List<Expression<Func<Mantenimiento, object>>>()
            //{
            //    t => t.TipoMantenimiento,
            //    t => t.Pozo,
            //    t => t.MantenimientoTrabajadores.Where(t => t.Estado == true),
            //    t => t.MedicionMantenimiento,
            //    t => t.CambioEquipos,
            //};
            Mantenimiento? mantenimiento = await _mantenimientoRepository.FindByIdAsync(predicate, includes: query => query
                                                                                                        .Include(t => t.TipoMantenimiento)
                                                                                                        .Include(t => t.Pozo.Ubicacion)
                                                                                                        .Include(t => t.MantenimientoTrabajadores
                                                                                                            .Where(t => t.Estado == true))
                                                                                                            .ThenInclude(t => t.Trabajador)
                                                                                                        .Include(t => t.MedicionMantenimiento)
                                                                                                        .Include(t => t.CambioEquipos));
            if (mantenimiento is null) throw MantenimientoNotFound(id);

            return mantenimiento.ToCompletoDto();
        }

        private NotFoundCoreException MantenimientoNotFound(int id)
        {
            return new NotFoundCoreException("Mantenimiento no encontrado para el id: " + id);
        }
    }
}
