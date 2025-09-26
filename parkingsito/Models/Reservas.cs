namespace parkingsito.Models
{
    public class Reservas
    {
        public int Id { get; set; }
        public int VehiculoId { get; set; }
        public required Vehiculo Vehiculo { get; set; }

        public int UsuarioId { get; set; }
        public required User Usuario { get; set; }
        public DateTime FechaReserva { get; set; }
        public DateTime? ExpiraEn { get; set; }
        public bool Activa { get; set; }

    }
}
