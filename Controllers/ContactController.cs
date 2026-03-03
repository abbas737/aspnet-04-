using Microsoft.AspNetCore.Mvc;
using MyProfile_site.Models;
using System.Net.Mail;
using System.Net;

namespace MyProfile_site.Controllers;

public class ContactController : Controller
{
    private readonly IConfiguration _config;

    public ContactController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Index(ContactFormModel model)
    {
        if (!ModelState.IsValid) return View(model);

        // SMTP parametrləri appsettings.json-dan
        var smtpHost = _config["Smtp:Host"];
        var smtpPort = int.Parse(_config["Smtp:Port"]!);
        var smtpUser = _config["Smtp:User"];
        var smtpPass = _config["Smtp:Pass"];
        var myEmail = _config["Smtp:User"];

        try
        {
            // Mesajı sizə göndərmək
            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUser, smtpPass),
                EnableSsl = true
            };

            var mail = new MailMessage();
            mail.From = new MailAddress(model.Email, model.Name);
            mail.To.Add(myEmail!);
            mail.Subject = "Yeni mesaj sizin vizitka saytınızdan";
            mail.Body = model.Message;
            client.Send(mail);

            // Təşəkkür mesajı yazana göndərmək
            var thankMail = new MailMessage();
            thankMail.From = new MailAddress(myEmail, "Portfolio Owner");
            thankMail.To.Add(model.Email);
            thankMail.Subject = "Təşəkkürlər!";
            thankMail.Body = $"Salam {model.Name}, mesajınızı aldım, təşəkkür edirəm!";
            client.Send(thankMail);

            ViewBag.Success = "Mesajınız göndərildi!";
            ModelState.Clear();
        }
        catch
        {
            ViewBag.Error = "Mesaj göndərərkən xəta baş verdi!";
        }

        return View();
    }
}
