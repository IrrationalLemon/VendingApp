using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class ТипОплаты
{
    public int Код { get; set; }

    public string Название { get; set; } = null!;

    public virtual ICollection<Продажа> Продажаs { get; set; } = new List<Продажа>();
}
