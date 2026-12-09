using Electrobombas.Application.Dtos.CambioEquipos.Extensions;
using Electrobombas.Application.Dtos.MantenimientoTrabajadores.Extensions;
using Electrobombas.Application.Dtos.MedicionMantenimientos.Extensions;
using Electrobombas.Application.Dtos.Pozos.Extensions;
using Electrobombas.Application.Dtos.TablaComunes.Extensions;
using Electrobombas.Domain.Models;

namespace Electrobombas.Application.Dtos.Mantenimientos.Extensions
{
    public static class MantenimientoExtensions
    {
        extension(Mantenimiento mantenimiento)
        {
            public MantenimientoDto ToDto(bool includePozo = true) => new()
            {
                Id = mantenimiento.Id,
                Fecha = mantenimiento.Fecha,
                HoraInicio = mantenimiento.HoraInicio,
                HoraFin = mantenimiento.HoraFin,
                IdPozo = mantenimiento.IdPozo,
                IdTipoMantenimiento = mantenimiento.IdTipoMantenimiento,
                Observaciones = mantenimiento.Observaciones,
                Estado = mantenimiento.Estado,
                Pozo = includePozo ? mantenimiento?.Pozo?.ToDto() : null,
                TipoMantenimiento = mantenimiento?.TipoMantenimiento?.ToDto(),
                Trabajadores = mantenimiento?.MantenimientoTrabajadores?.ToDtoList(includeMantenimiento: false)
            };

            public MantenimientoCompletoDto ToCompletoDto(bool includePozo = true) => new()
            {
                Id = mantenimiento.Id,
                Fecha = mantenimiento.Fecha,
                HoraInicio = mantenimiento.HoraInicio,
                HoraFin = mantenimiento.HoraFin,
                IdPozo = mantenimiento.IdPozo,
                IdTipoMantenimiento = mantenimiento.IdTipoMantenimiento,
                Observaciones = mantenimiento.Observaciones,
                Estado = mantenimiento.Estado,
                MedicionMantenimiento = mantenimiento?.MedicionMantenimiento?.ToDto(),
                Pozo = includePozo ? mantenimiento?.Pozo?.ToDto() : null,
                TipoMantenimiento = mantenimiento?.TipoMantenimiento?.ToDto(),
                Trabajadores = mantenimiento?.MantenimientoTrabajadores?.ToDtoList(includeMantenimiento: false),
                CambioEquipos = mantenimiento?.CambioEquipos?.ToDtoList()
            };

            public void ApplyFrom(MantenimientoSaveDto saveDto)
            {
                mantenimiento.Fecha = saveDto.Fecha;
                mantenimiento.HoraInicio = saveDto.HoraInicio;
                mantenimiento.HoraFin = saveDto.HoraFin;
                mantenimiento.IdPozo = saveDto.IdPozo;
                mantenimiento.IdTipoMantenimiento = saveDto.IdTipoMantenimiento;
                mantenimiento.Observaciones = saveDto.Observaciones;
            }

            public void ApplyFrom(MantenimientoCompletoSaveDto saveDto)
            {
                mantenimiento.Fecha = saveDto.Fecha;
                mantenimiento.HoraInicio = saveDto.HoraInicio;
                mantenimiento.HoraFin = saveDto.HoraFin;
                mantenimiento.IdPozo = saveDto.IdPozo;
                mantenimiento.IdTipoMantenimiento = saveDto.IdTipoMantenimiento;
                mantenimiento.Observaciones = saveDto.Observaciones;
            }
        }

        extension(MantenimientoSaveDto mantenimientoSave)
        {
            public Mantenimiento ToMantenimiento() => new()
            {
                Fecha = mantenimientoSave?.Fecha,
                HoraInicio = mantenimientoSave?.HoraInicio,
                HoraFin = mantenimientoSave?.HoraFin,
                IdPozo = mantenimientoSave?.IdPozo,
                IdTipoMantenimiento = mantenimientoSave?.IdTipoMantenimiento,
                Observaciones = mantenimientoSave?.Observaciones,
            };
        }

        extension(IEnumerable<Mantenimiento> mantenimientos)
        {
            public List<MantenimientoDto> ToDtoList(bool includePozo = true) => mantenimientos.Select(m => m.ToDto(includePozo)).ToList();
        }
    }
}
