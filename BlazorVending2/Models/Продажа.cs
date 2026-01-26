using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Продажа
{
    public int Код { get; set; }

    public int? КодТовар { get; set; }

    public int Количество { get; set; }

    public double СуммаПродажи { get; set; }

    public DateTime ДатаВремяПродажи { get; set; }

    public int? КодТипОплаты { get; set; }

    public virtual ICollection<ВендинговыйАппарат> ВендинговыйАппаратs { get; set; } = new List<ВендинговыйАппарат>();

    public virtual ТипОплаты? КодТипОплатыNavigation { get; set; }

    public virtual Товар? КодТоварNavigation { get; set; }
}
