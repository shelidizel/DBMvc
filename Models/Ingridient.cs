using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DBMvc.Models;

[Table("ingridients")]
public partial class Ingridient
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(10)]
    public string? Name { get; set; }

    [StringLength(10)]
    public string? Image { get; set; }

    [StringLength(10)]
    public string? Price { get; set; }

    [InverseProperty("Ingridient")]
    public virtual ICollection<DishIngredient> DishIngredients { get; set; } = new List<DishIngredient>();
}
