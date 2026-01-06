using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace solicitudempresarial.Models;

[Table("roles")]
public partial class Role
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Nombre { get; set; }

    [ForeignKey("IdRol")]
    [InverseProperty("IdRols")]
    public virtual ICollection<Usuario> IdUsuarios { get; set; } = new List<Usuario>();
}
