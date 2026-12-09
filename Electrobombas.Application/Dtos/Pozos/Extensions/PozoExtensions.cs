using Electrobombas.Application.Dtos.Mantenimientos.Extensions;
using Electrobombas.Application.Dtos.MedicionMantenimientos.Extensions;
using Electrobombas.Application.Dtos.TablaComunes.Extensions;
using Electrobombas.Domain.Models;

namespace Electrobombas.Application.Dtos.Pozos.Extensions
{
    public static class PozoExtensions
    {
        extension(Pozo pozo)
        {
            public PozoDto ToDto(MedicionMantenimiento? medicionMantenimiento = null) => new()
            {
                Id = pozo.Id,
                Numero = pozo.Numero,
                Marca = pozo.Marca,
                Diametro = pozo.Diametro,
                HpActual = pozo.HpActual,
                RpmActual = pozo.RpmActual,
                SerieMotorActual = pozo.SerieMotorActual,
                SerieBombaActual = pozo.SerieBombaActual,
                IdUbicacion = pozo.IdUbicacion,
                Estado = pozo.Estado,
                Ubicacion = pozo?.Ubicacion?.ToDto(),
                Mantenimientos = pozo?.Mantenimientos?.ToDtoList(includePozo: false),
                UltimoMantenimiento = medicionMantenimiento is null ? null : medicionMantenimiento?.ToDto()
            };

            public void ApplyFrom(PozoSaveDto saveDto)
            {
                pozo.Numero = saveDto.Numero;
                pozo.Marca = saveDto.Marca;
                pozo.Diametro = saveDto.Diametro;
                pozo.HpActual = saveDto.HpActual;
                pozo.RpmActual = saveDto.RpmActual;
                pozo.SerieMotorActual = saveDto.SerieMotorActual;
                pozo.SerieBombaActual = saveDto.SerieBombaActual;
                pozo.IdUbicacion = saveDto.IdUbicacion;
            }
        }

        extension(PozoSaveDto pozoSave)
        {
            public Pozo ToPozo() => new()
            {
                Numero = pozoSave?.Numero,
                Diametro = pozoSave?.Diametro,
                Marca = pozoSave?.Marca,
                HpActual = pozoSave?.HpActual,
                RpmActual = pozoSave?.RpmActual,
                SerieMotorActual = pozoSave?.SerieMotorActual,
                SerieBombaActual = pozoSave?.SerieBombaActual,
                IdUbicacion = pozoSave?.IdUbicacion
            };
        }

        extension(IEnumerable<Pozo> pozos)
        {
            public List<PozoDto> ToDtoList() => pozos.Select(p => p.ToDto()).ToList();
        }
    }
}
