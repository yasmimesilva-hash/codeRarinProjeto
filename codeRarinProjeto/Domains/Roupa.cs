using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace codeRarinProjeto.Domains;

public partial class Roupa
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(300)]
    [Unicode(false)]
    public string? Descricao { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Preco { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Tamanho { get; set; }

    [InverseProperty("Roupa")]
    public virtual ICollection<RoupaImagen> RoupaImagens { get; set; } = new List<RoupaImagen>();

    [ForeignKey("RoupaId")]
    [InverseProperty("Roupas")]
    public virtual ICollection<Categoria> Categoria { get; set; } = new List<Categoria>();
}
