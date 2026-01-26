using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Товар
{
    public int Код { get; set; }

    public string Название { get; set; } = null!;

    public string? Описание { get; set; }

    public double Цена { get; set; }

    public int Количество { get; set; }

    public int МинимальноеКоличество { get; set; }

    public int СредниеПродажи { get; set; }

    public virtual ICollection<Продажа> Продажаs { get; set; } = new List<Продажа>();
}
