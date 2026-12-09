using Electrobombas.Application.Dtos.CambioEquipos;
using Electrobombas.Application.Dtos.MantenimientoTrabajadores;
using Electrobombas.Application.Dtos.MedicionMantenimientos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Electrobombas.Application.Dtos.Mantenimientos
{
    public class MantenimientoCompletoSaveDto
    {
        public DateTime? Fecha { get; set; }
        public TimeOnly? HoraInicio { get; set; }
        public TimeOnly? HoraFin { get; set; }
        public int? IdPozo { get; set; }
        public int? IdTipoMantenimiento { get; set; }
        public int? IdCambioEquipoBomba { get; set; }
        public int? IdCambioEquipoMotor { get; set; }
        public int? IdMedicionMantenimiento { get; set; }
        public string? Observaciones { get; set; }
        public bool? CambioMotor { get; set; }
        public bool? CambioBomba { get; set; }
        public MedicionMantenimientoSaveDto? MedicionMantenimientoSave { get; set; }
        public CambioEquipoSaveDto? CambioEquipoMotorSave { get; set; }
        public CambioEquipoSaveDto? CambioEquipoBombaSave { get; set; }
        public List<MantenimientoTrabajadorSaveDto>? MantenimientoTrabajadoresSave { get; set; }
        public List<int>? IdTrabajadores { get; set; }
    }
}
