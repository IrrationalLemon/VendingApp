using VendingAPI.Models;

namespace VendingAPI.Services
{
    public class UserRepository
    {
        private readonly VendingMachinesContext _context;
        public UserRepository(VendingMachinesContext context)
        {
            _context = context; 
        }

        public void Add(Пользователь пользователь)
        {
            _context.Add(пользователь);
            _context.SaveChanges();
        }

        public Пользователь? GetByUserEmail(string email)
        {
            return _context.Пользовательs.FirstOrDefault(e => e.ЭлектроннаяПочта == email);
        }
    }
}
