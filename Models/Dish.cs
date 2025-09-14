using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DBMvc.Models;

[Table("dishes")]
public partial class Dish
{
    [Key]
    public int Id { get; set; }

    [StringLength(10)]
    public string? Name { get; set; }

    [StringLength(10)]
    public string? Image { get; set; }

    public int? Price { get; set; }

    [InverseProperty("Dish")]
    public virtual ICollection<DishIngredient> DishIngredients { get; set; } = new List<DishIngredient>();
}
