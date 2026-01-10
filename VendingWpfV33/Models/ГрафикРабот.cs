using System;
using System.Collections.Generic;

namespace VendingWpfV33.Models;

public partial class ГрафикРабот
{
    public int Код { get; set; }

    public int? КодСотрудник { get; set; }

    public int? КодСмена { get; set; }

    public virtual Смена? КодСменаNavigation { get; set; }

    public virtual Сотрудник? КодСотрудникNavigation { get; set; }
}
