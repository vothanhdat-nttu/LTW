using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW1.Models;

[Table("p1")]
public partial class P1
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string? Name { get; set; }

    [Column(TypeName = "money")]
    public decimal? Price { get; set; }

    public int? Quantity { get; set; }

    [Column("image")]
    [StringLength(200)]
    public string? Image { get; set; }

    public int? CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("P1s")]
    public virtual Category? Category { get; set; }
}
