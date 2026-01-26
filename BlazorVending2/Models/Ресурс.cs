using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Ресурс
{
    public int Код { get; set; }

    public int Часы { get; set; }

    public virtual ICollection<ВендинговыйАппарат> ВендинговыйАппаратs { get; set; } = new List<ВендинговыйАппарат>();
}
