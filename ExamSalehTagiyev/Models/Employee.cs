namespace ExamSalehTagiyev.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public string ImagePath { get; set; }=string.Empty;
    public string Position { get; set; } = string.Empty;

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;

}
