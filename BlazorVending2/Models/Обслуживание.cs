using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Обслуживание
{
    public int Код { get; set; }

    public int? КодВремяОбслуживания { get; set; }

    public int? КодМежпроверочногоИнтервала { get; set; }

    public DateOnly ДатаОбслуживания { get; set; }

    public string? ОписаниеРаботы { get; set; }

    public virtual ICollection<ВендинговыйАппарат> ВендинговыйАппаратs { get; set; } = new List<ВендинговыйАппарат>();

    public virtual ICollection<Заявка> Заявкаs { get; set; } = new List<Заявка>();

    public virtual ВремяОбслуживания? КодВремяОбслуживанияNavigation { get; set; }

    public virtual МежпроверочныйИнтервал? КодМежпроверочногоИнтервалаNavigation { get; set; }
}
