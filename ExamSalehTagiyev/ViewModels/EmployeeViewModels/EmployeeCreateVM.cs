using System.ComponentModel.DataAnnotations;

namespace ExamSalehTagiyev.ViewModels.EmployeeViewModels;

public class EmployeeCreateVM
{
    public int Id { get; set; }
    [Required,MaxLength(256),MinLength(3)]
    public string Name { get; set; } = string.Empty;
    [Required]
    public IFormFile Image { get; set; } = null!;
    [Required,MaxLength(1024),MinLength(3)]
    public string Position { get; set; } = string.Empty;
    [Required]
    public int TeamId { get; set; } 
}
