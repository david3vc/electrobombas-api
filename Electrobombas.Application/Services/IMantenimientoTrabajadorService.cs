using Electrobombas.Application.Cores.Services;
using Electrobombas.Application.Dtos.MantenimientoTrabajadores;
using System;
using System.Collections.Generic;
using System.Text;

namespace Electrobombas.Application.Services
{
    public interface IMantenimientoTrabajadorService : ICrudService<MantenimientoTrabajadorDto, MantenimientoTrabajadorSaveDto, int>
    {
        Task<List<MantenimientoTrabajadorDto>> CreateListAsync(List<MantenimientoTrabajadorSaveDto> saveDto);
        Task ReplaceAllByMantenimientoAsync(int idMantenimiento, IReadOnlyList<int> idsTrabajadores);
    }
}
