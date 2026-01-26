using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class СтранаПроизводства
{
    public int Код { get; set; }

    public string Название { get; set; } = null!;

    public virtual ICollection<ВендинговыйАппарат> ВендинговыйАппаратs { get; set; } = new List<ВендинговыйАппарат>();
}
