using System.Security.Cryptography;
using System.Text;
using dotnet_Eticaret.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_Eticaret.Controllers
{
    public class BaseController : Controller
    {
        protected readonly DataContext _context;
        public BaseController(DataContext context)
        {
            _context = context;
        }
        
        protected string HashPassword(string password)
        {
            var bytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = SHA256.HashData(bytes);
            return Convert.ToHexString(hashBytes);
        }
    }
}
