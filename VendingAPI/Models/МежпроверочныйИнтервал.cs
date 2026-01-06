using System;
using System.Collections.Generic;

namespace VendingAPI.Models;

public partial class МежпроверочныйИнтервал
{
    public int Код { get; set; }

    public int КоличествоМесяцев { get; set; }

    public virtual ICollection<Обслуживание> Обслуживаниеs { get; set; } = new List<Обслуживание>();
}
