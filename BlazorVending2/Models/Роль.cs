using System;
using System.Collections.Generic;

namespace BlazorVending2.Models;

public partial class Роль
{
    public int Код { get; set; }

    public string Название { get; set; } = null!;

    public virtual ICollection<Пользователь> Пользовательs { get; set; } = new List<Пользователь>();
}
