using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace solicitudempresarial.DAO
{
    public class SolicitudDAO
    {
        public DateOnly? Fecha { get; set; }

        public string? TipoCredito { get; set; }

        public double? Monto { get; set; }

        public string? Estado { get; set; }

        public string? Prioridad { get; set; }

        public int? Idusuario { get; set; }
    }
}
