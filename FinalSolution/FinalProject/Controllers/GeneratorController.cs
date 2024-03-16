using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FinalProject.Models;


namespace FinalProject.Controllers;

public class GeneratorController : Controller
{
    private readonly ILogger<GeneratorController> _logger;

    public GeneratorController(ILogger<GeneratorController> logger)
    {
        _logger = logger;
    }

    public IActionResult Generator(string words, int passwordLength, bool includeExclamation,
                            bool includeQuestion, bool includeAtSymbol, bool includePound,
                            bool includeDollarSign, bool includePercent, bool includeAndSymbol,
                            bool includeAsterisk, bool includeParenthsis, bool includeBrackets,
                            bool includeDash, bool includePeriod, bool includeColon, bool includeSemiColon)
    {
        Generate Generated = null;
        if (!string.IsNullOrEmpty(words))
        {
        Generated = new Generate(words, passwordLength, includeExclamation,
                            includeQuestion, includeAtSymbol, includePound,
                            includeDollarSign, includePercent, includeAndSymbol,
                            includeAsterisk, includeParenthsis, includeBrackets,
                            includeDash, includePeriod, includeColon, includeSemiColon);
        return View(Generated);
        }
        else
        {
            return View(Generated);
        }
    
    }
}