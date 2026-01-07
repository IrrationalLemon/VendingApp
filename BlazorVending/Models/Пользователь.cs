using System;
using System.Collections.Generic;

namespace BlazorVending.Models;

public partial class Пользователь
{
    public int Код { get; set; }

    public string Фамилия { get; set; } = null!;

    public string Имя { get; set; } = null!;

    public string Отчество { get; set; } = null!;

    public string ЭлектроннаяПочта { get; set; } = null!;

    public string Пароль { get; set; } = null!;

    public int КодРоль { get; set; }

    public virtual ICollection<ВендинговыйАппарат> ВендинговыйАппаратs { get; set; } = new List<ВендинговыйАппарат>();

    public virtual Роль КодРольNavigation { get; set; } = null!;
}
