using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Заявка
{
    public int Код { get; set; }

    public int КодПриоритет { get; set; }

    public int КодОбслуживание { get; set; }

    public long КодВендинговыйАппарат { get; set; }

    public string? Описание { get; set; }

    public virtual ВендинговыйАппарат КодВендинговыйАппаратNavigation { get; set; } = null!;

    public virtual Обслуживание КодОбслуживаниеNavigation { get; set; } = null!;

    public virtual Приоритет КодПриоритетNavigation { get; set; } = null!;
}
