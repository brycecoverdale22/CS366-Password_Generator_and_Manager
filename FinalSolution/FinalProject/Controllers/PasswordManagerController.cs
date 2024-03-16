using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FinalProject.Models;

namespace FinalProject.Controllers;

public class PasswordManagerController : Controller
{
    private readonly ILogger<PasswordManagerController> _logger;

    public PasswordManagerController(ILogger<PasswordManagerController> logger)
    {
        _logger = logger;
    }

    public IActionResult PasswordManager()
    {
        return View();
    }
}