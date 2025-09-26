namespace parkingsito.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public required User Usuario { get; set; }
    }
}
