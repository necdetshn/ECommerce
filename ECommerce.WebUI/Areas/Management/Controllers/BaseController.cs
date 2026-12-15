using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Security.Cryptography;
using ECommerce.DataAccess.Context;

namespace ECommerce.WebUI.Areas.Management.Controllers;

[Area("Management")]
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