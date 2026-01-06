using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace solicitudempresarial.Models;

[Table("solicitud")]
public partial class Solicitud
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("fecha")]
    public DateOnly? Fecha { get; set; }

    [Column("tipo_credito")]
    [StringLength(100)]
    [Unicode(false)]
    public string? TipoCredito { get; set; }

    [Column("monto")]
    public double? Monto { get; set; }

    [Column("estado")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Estado { get; set; }

    [Column("prioridad")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Prioridad { get; set; }

    [Column("idusuario")]
    public int? Idusuario { get; set; }

    [ForeignKey("Idusuario")]
    [InverseProperty("Solicituds")]
    public virtual Usuario? IdusuarioNavigation { get; set; }
}
