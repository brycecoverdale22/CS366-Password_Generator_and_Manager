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
        return View(new PasswordManager());
    }

    [HttpPost]
    public IActionResult PasswordManager(PasswordManager pM)
    {

        if (pM != null)
        {
            if (pM.PasswordList.Count < 1)
            {
                for (int i = 0; i < pM.NumOfPasswords; i++)
                {
                    pM.PasswordList.Add(new Password());
                }
            }

            if (pM.Preference == 1)
            {
                Debug.WriteLine($"Account: {pM.PasswordList[1].Account}");
                Debug.WriteLine($"PasswordString: {pM.PasswordList[1].PasswordString}");
            }
            if (pM.Preference == 2)
            {
                Debug.WriteLine($"Account: {pM.PasswordList[0].Account}");
                Debug.WriteLine($"PasswordGeneratorString: {pM.PasswordList[0].PasswordGeneratorString}");
                Debug.WriteLine($"PasswordLength: {pM.PasswordList[0].PasswordLength}");
            }
            if (pM.Preference == 3)
            {
                Debug.WriteLine(pM.PasswordList[0].Account);
            }
            Debug.WriteLine($"Preference: {pM.Preference}");
            Debug.WriteLine($"NumOfPasswords:{pM.NumOfPasswords}");
            return View(pM);
        }
        else
        {
            pM = new PasswordManager();
            return View(pM);
        }

    }
}