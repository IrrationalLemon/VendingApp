using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Календарь
{
    public int Код { get; set; }

    public DateOnly? ДатаПоследнейПроверки { get; set; }

    public DateOnly? ДатаИнвентаризации { get; set; }

    public virtual ICollection<ВендинговыйАппарат> ВендинговыйАппаратs { get; set; } = new List<ВендинговыйАппарат>();
}
