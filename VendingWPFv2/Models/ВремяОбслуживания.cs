using System;
using System.Collections.Generic;

namespace VendingWPFv2.Models;

public partial class ВремяОбслуживания
{
    public int Код { get; set; }

    public int Часы { get; set; }

    public virtual ICollection<Обслуживание> Обслуживаниеs { get; set; } = new List<Обслуживание>();
}
