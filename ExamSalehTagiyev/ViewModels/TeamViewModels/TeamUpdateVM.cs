using System.ComponentModel.DataAnnotations;

namespace ExamSalehTagiyev.ViewModels.TeamViewModels;

public class TeamUpdateVM
{
    public int Id { get; set; }
    [Required, MaxLength(256), MinLength(3)]
    public string Name { get; set; } = string.Empty;
}
