using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DBMvc.Models;

[Table("dishIngredients")]
public partial class DishIngredient
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("dishId")]
    public int? DishId { get; set; }

    [Column("ingridientId")]
    public int? IngridientId { get; set; }

    [ForeignKey("DishId")]
    [InverseProperty("DishIngredients")]
    public virtual Dish? Dish { get; set; }

    [ForeignKey("IngridientId")]
    [InverseProperty("DishIngredients")]
    public virtual Ingridient? Ingridient { get; set; }
}
