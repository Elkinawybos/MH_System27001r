using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class StoreConsumption
{
    public int ConsumptionId { get; set; }

    public DateOnly MealDate { get; set; }

    public string MealType { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public decimal QuantityConsumed { get; set; }
}
