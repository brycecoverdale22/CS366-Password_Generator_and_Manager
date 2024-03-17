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
                    pM.PasswordList.Add(new Account());
                }
            }

            if (pM.Preference == 1)
            {

                
                Debug.WriteLine($"PasswordList length: {pM.PasswordList.Count}");
                Debug.WriteLine($"Account: {pM.PasswordList[0].AccountName}");
                Debug.WriteLine($"PasswordString: {pM.PasswordList[0].PasswordString}");
                pM.IsPasswordEntered = true;
                if (!string.IsNullOrEmpty(pM.PasswordList[0].AccountName))
                {
                    pM.IsPasswordGenerated = true;
                }
            }
            if (pM.Preference == 2)
            {

                if (!string.IsNullOrEmpty(pM.PasswordList[0].AccountName))
                {
                    foreach (var account in pM.PasswordList)
                    {
                        // Debug.WriteLine($"Password Generator String for account {account.AccountName}: {account.PasswordGeneratorString}");
                        Generate newPassword = new Generate(account.PasswordGeneratorString, account.PasswordLength);
                        account.PasswordString = newPassword.Password;
                        // Debug.WriteLine($"Password String for account {account.AccountName}: {account.PasswordString}");
                    }
                    pM.IsPasswordGenerated = true;
                }
            }
            if (pM.Preference == 3)
            {
                if (!string.IsNullOrEmpty(pM.PasswordList[0].AccountName))
                {
                    foreach (var account in pM.PasswordList)
                    {
                        
                        Generate newPassword = new Generate(16);
                        account.PasswordString = newPassword.Password;
                        // Debug.WriteLine($"Password String for account {account.AccountName}: {account.PasswordString}");
                    }
                    pM.IsPasswordGenerated = true;
                }
            }
            Debug.WriteLine($"{pM.IsPasswordGenerated}");
            Debug.WriteLine($"preference: {pM.Preference}");
            return View(pM);
        }
        else
        {
            pM = new PasswordManager();
            return View(pM);
        }

    }
}