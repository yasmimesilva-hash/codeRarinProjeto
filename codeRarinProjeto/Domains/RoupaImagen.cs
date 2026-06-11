using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace codeRarinProjeto.Domains;

public partial class RoupaImagen
{
    [Key]
    public int Id { get; set; }

    public int RoupaId { get; set; }

    [StringLength(255)]
    public string CaminhoImagem { get; set; } = null!;

    [ForeignKey("RoupaId")]
    [InverseProperty("RoupaImagens")]
    public virtual Roupa Roupa { get; set; } = null!;
}
