using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RCLComum.Services
{
    public interface IAuthService
    {
        Task<bool> Login(string email, string password);
        Task Logout();
        Task<bool> Register(string nome, string apelido, string email, string password, long? nif);
    }
}
