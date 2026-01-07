using System;
using System.Collections.Generic;

namespace BlazorVending.Models;

public partial class Сотрудник
{
    public int Код { get; set; }

    public string? Фамилия { get; set; }

    public string? Имя { get; set; }

    public string? Отчество { get; set; }

    public virtual ICollection<ВендинговыйАппарат> ВендинговыйАппаратs { get; set; } = new List<ВендинговыйАппарат>();
}
