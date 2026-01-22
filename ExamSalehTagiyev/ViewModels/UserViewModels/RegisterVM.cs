using System.ComponentModel.DataAnnotations;
using ExamSalehTagiyev.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ExamSalehTagiyev.ViewModels.UserViewModels;

public class RegisterVM
{
    [Required,MaxLength(256),MinLength(3)]
    public string FullName { get; set; }=string.Empty;
    [Required,EmailAddress]
    public string Email { get; set; }=string.Empty;
    [Required,MaxLength(256),MinLength(3)]
    public string UserName { get; set; }=string.Empty;
    [Required,MaxLength(256),MinLength(3),DataType(DataType.Password)]
    public string Password { get; set; }=string.Empty;
    [Required,MaxLength(256),MinLength(3),DataType(DataType.Password),Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;
   
}
