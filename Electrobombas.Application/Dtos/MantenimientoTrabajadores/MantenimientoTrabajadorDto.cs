using Electrobombas.Application.Dtos.Mantenimientos;
using Electrobombas.Application.Dtos.TablaComunes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Electrobombas.Application.Dtos.MantenimientoTrabajadores
{
    public class MantenimientoTrabajadorDto
    {
        public int Id { get; set; }
        public int? IdMantenimiento { get; set; }
        public int? IdTrabajador { get; set; }
        public bool Estado { get; set; }
        public MantenimientoDto? Mantenimiento { get; set; }
        public TablaComunDto? Trabajador { get; set; }
    }
}
