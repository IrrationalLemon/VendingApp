namespace VendingAPI.Models
{
    public partial class ЗапросРегистрацииПользователя
    {
        public string Фамилия { get; set; } = null!;

        public string Имя { get; set; } = null!;

        public string Отчество { get; set; } = null!;

        public string ЭлектроннаяПочта { get; set; } = null!;

        public string Пароль { get; set; } = null!;

        public int КодРоль { get; set; }
    }
}
