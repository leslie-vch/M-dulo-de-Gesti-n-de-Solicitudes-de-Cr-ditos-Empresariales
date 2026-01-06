namespace solicitudempresarial.DAO
{
    public class SoliDAO
    {
        public DateOnly? Fecha { get; set; }

        public string? TipoCredito { get; set; }

        public double? Monto { get; set; }

        public string? Estado { get; set; }

        public string? Prioridad { get; set; }
        public UserDAO Usuarios { get; set; }
    }
}
