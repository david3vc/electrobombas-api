using Electrobombas.Application.Dtos.CambioEquipos;
using Electrobombas.Application.Dtos.MantenimientoTrabajadores;
using Electrobombas.Application.Dtos.MedicionMantenimientos;

namespace Electrobombas.Application.Dtos.Mantenimientos
{
    public class MantenimientoSaveDto
    {
        public DateTime? Fecha { get; set; }
        public TimeOnly? HoraInicio { get; set; }
        public TimeOnly? HoraFin { get; set; }
        public int? IdPozo { get; set; }
        public int? IdTipoMantenimiento { get; set; }
        public string? Observaciones { get; set; }
        public bool? CambioMotor { get; set; }
        public bool? CambioBomba { get; set; }
        public MedicionMantenimientoSaveDto? MedicionMantenimientoSave { get; set; }
        public CambioEquipoSaveDto? CambioEquipoMotorSave { get; set; }
        public CambioEquipoSaveDto? CambioEquipoBombaSave { get; set; }
        public List<MantenimientoTrabajadorSaveDto>? MantenimientoTrabajadoresSave { get; set; }
    }
}
