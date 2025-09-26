using System;
using System.Collections.Generic;

namespace parkingsito.Models
{
    public class Parqueo
    {
        public int Id { get; set; }  
        
        public int VehiculoId { get; set; }
        public required Vehiculo Vehiculo { get; set; }

        public int UsuarioId { get; set; }
        public required User Usuario { get; set; }

        
        public DateTime FechaEntrada { get; set; }
        public DateTime? FechaSalida { get; set; }
        public required string Estado { get; set; }
        public double TotalPagar { get; set; }
    }
}