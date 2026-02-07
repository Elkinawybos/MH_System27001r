using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class Recipe
{
    public int RecipeId { get; set; }

    public int ItemId { get; set; }

    public string IngredientName { get; set; } = null!;

    public decimal Quantity { get; set; }

    public string? Unit { get; set; }

    public string? RecipeUsageType { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual CafeteriaItem Item { get; set; } = null!;
}
