using System.ComponentModel.DataAnnotations;

namespace MyProfile_site.Models;

public class ContactFormModel
{
    [Required(ErrorMessage = "Adınızı daxil edin")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "E-poçtunuzu daxil edin")]
    [EmailAddress(ErrorMessage = "Düzgün e-poçt ünvanı daxil edin")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Mesajınızı daxil edin")]
    public string Message { get; set; } = "";
}
