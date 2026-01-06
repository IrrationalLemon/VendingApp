using Microsoft.AspNetCore.Identity;
using VendingAPI.Models;

namespace VendingAPI.Services
{
    public class UserService(UserRepository userRepository, JwtService jwtService)
    {
        public void Register(string firstName, string lastName, string thirdName, string email, string password, int roleId)
        {
            var user = new Пользователь()
            {
                Фамилия = lastName,
                Имя = firstName,
                Отчество = thirdName,
                ЭлектроннаяПочта = email,
                КодРоль = roleId
            };

            var passwordHasher = new PasswordHasher<Пользователь>();
            var passHash = passwordHasher.HashPassword(user, password);
            user.Пароль = passHash;

            userRepository.Add(user);
        }

        public string Login(string email, string password)
        {
            var user = userRepository.GetByUserEmail(email);
            var result = new PasswordHasher<Пользователь>().VerifyHashedPassword(user, user.Пароль, password);

            if(result == PasswordVerificationResult.Success)
            {
                return jwtService.GenerateToken(user);
            }
            else
            {
                throw new Exception("Пользователь не авторизован.");
            }
        }
    }
}
