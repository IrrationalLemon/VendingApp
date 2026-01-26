using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Приоритет
{
    public int Код { get; set; }

    public string? Название { get; set; }

    public virtual ICollection<Заявка> Заявкаs { get; set; } = new List<Заявка>();
}
