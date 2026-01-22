namespace ExamSalehTagiyev.ViewModels.EmployeeViewModels;

public class EmployeeGetVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;

    public string TeamName { get; set; } = string.Empty;
}
