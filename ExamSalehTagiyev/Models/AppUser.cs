using Microsoft.AspNetCore.Identity;

namespace ExamSalehTagiyev.Models;

public class AppUser:IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
