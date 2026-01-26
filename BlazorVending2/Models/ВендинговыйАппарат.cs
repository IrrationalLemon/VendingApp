using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class ВендинговыйАппарат
{
    public long Код { get; set; }

    public string Местоположение { get; set; } = null!;

    public string Модель { get; set; } = null!;

    public double Доход { get; set; }

    public long СерийныйНомер { get; set; }

    public long ИнвентарныйНомер { get; set; }

    public DateOnly? ДатаИзготовления { get; set; }

    public DateOnly? ДатаНачалаЭксплуатации { get; set; }

    public int КодИзготовитель { get; set; }

    public int КодКалендарь { get; set; }

    public int КодРесурс { get; set; }

    public int КодСтатус { get; set; }

    public int КодТипАппарата { get; set; }

    public int КодСтранаПроизводства { get; set; }

    public int? КодСотрудник { get; set; }

    public int? КодПользователь { get; set; }

    public int? КодПродажа { get; set; }

    public int? КодОбслуживание { get; set; }

    public virtual ICollection<Заявка> Заявкаs { get; set; } = new List<Заявка>();

    public virtual Изготовитель КодИзготовительNavigation { get; set; } = null!;

    public virtual Календарь КодКалендарьNavigation { get; set; } = null!;

    public virtual Обслуживание? КодОбслуживаниеNavigation { get; set; }

    public virtual Пользователь? КодПользовательNavigation { get; set; }

    public virtual Продажа? КодПродажаNavigation { get; set; }

    public virtual Ресурс КодРесурсNavigation { get; set; } = null!;

    public virtual Сотрудник? КодСотрудникNavigation { get; set; }

    public virtual Статус КодСтатусNavigation { get; set; } = null!;

    public virtual СтранаПроизводства КодСтранаПроизводстваNavigation { get; set; } = null!;

    public virtual ТипАппарата КодТипАппаратаNavigation { get; set; } = null!;
}
