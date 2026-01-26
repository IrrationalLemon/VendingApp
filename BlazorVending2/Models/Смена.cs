using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Смена
{
    public int Код { get; set; }

    public TimeOnly Начало { get; set; }

    public TimeOnly Оканчание { get; set; }

    public DateOnly? Дата { get; set; }

    public int? КодЗаявка { get; set; }

    public virtual ICollection<ГрафикРабот> ГрафикРаботs { get; set; } = new List<ГрафикРабот>();
}
