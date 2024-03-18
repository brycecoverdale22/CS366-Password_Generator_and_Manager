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
    // HttpGet
    public IActionResult Generator(string words, int passwordLength, bool includeExclamation, 
                            bool includeQuestion, bool includeAtSymbol, bool includePound,
                            bool includeDollarSign, bool includePercent, bool includeCaret, bool includeAndSymbol,
                            bool includeAsterisk, bool includeParenthsis, bool includeBrackets,
                            bool includeDash, bool includeUnderscore, bool includeEquals, bool includePlus, bool includeComma, bool includePeriod, bool includeAngleBrackets, bool includeColon, bool includeSemiColon)
    {
        Generate Generated = null;
        if (!string.IsNullOrEmpty(words))
        {
        Generated = new Generate(words, passwordLength, includeExclamation,
                            includeQuestion, includeAtSymbol, includePound,
                            includeDollarSign, includePercent, includeCaret, includeAndSymbol,
                            includeAsterisk, includeParenthsis, includeBrackets,
                            includeDash, includeUnderscore, includeEquals, includePlus, includeComma,includePeriod, includeAngleBrackets, includeColon, includeSemiColon);
        return View(Generated);
        }
        else
        {
            return View(Generated);
        }
    
    }
}