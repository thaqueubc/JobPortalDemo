namespace JobPortal.Models;

public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Company { get; set; } = "";
    public string Location { get; set; } = "";
    public string Type { get; set; } = "Full-time";   // Full-time, Part-time, Contract
    public string Salary { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime PostedOn { get; set; } = DateTime.Today;
}
