using Microsoft.AspNetCore.Mvc;
using dotnet_Eticaret.Models;
using Microsoft.AspNetCore.Authorization;
using System.Text;
using System.Security.Cryptography;

namespace dotnet_Eticaret.Areas.Admin.Controllers;

[Area("Admin")]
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