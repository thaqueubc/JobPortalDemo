using System.Collections.Concurrent;
using JobPortal.Models;

namespace JobPortal.Services;

/// <summary>
/// Simple in-memory store. Data resets whenever the app restarts.
/// Later you can swap this for Azure SQL / Cosmos DB as a next learning step.
/// </summary>
public class JobRepository
{
    private readonly List<Job> _jobs =
    [
        new() { Id = 1, Title = "Junior .NET Developer", Company = "Northwind Tech", Location = "Vancouver, BC",
                Type = "Full-time", Salary = "$65k - $80k", PostedOn = DateTime.Today.AddDays(-1),
                Description = "Build and maintain ASP.NET Core web apps. Experience with C# and SQL Server is a plus." },
        new() { Id = 2, Title = "Full Stack Developer", Company = "Contoso Ltd", Location = "Toronto, ON",
                Type = "Full-time", Salary = "$90k - $110k", PostedOn = DateTime.Today.AddDays(-3),
                Description = "Work across C#/.NET APIs and a React front end. Azure experience preferred." },
        new() { Id = 3, Title = "Cloud Engineer (Azure)", Company = "Fabrikam", Location = "Remote",
                Type = "Contract", Salary = "$70 - $85 / hr", PostedOn = DateTime.Today.AddDays(-5),
                Description = "Design and automate Azure infrastructure using Bicep and GitHub Actions." },
        new() { Id = 4, Title = "QA Analyst", Company = "Adventure Works", Location = "Calgary, AB",
                Type = "Part-time", Salary = "$35 / hr", PostedOn = DateTime.Today.AddDays(-7),
                Description = "Write and run manual and automated tests for our web platform." },
        new() { Id = 5, Title = "Senior Backend Developer", Company = "Tailspin Toys", Location = "Vancouver, BC",
                Type = "Full-time", Salary = "$120k - $140k", PostedOn = DateTime.Today.AddDays(-2),
                Description = "Lead backend development on high-traffic services built with .NET and SQL Server." },
        new() { Id = 6, Title = "Database Developer", Company = "Woodgrove Bank", Location = "Remote",
                Type = "Full-time", Salary = "$95k - $115k", PostedOn = DateTime.Today.AddDays(-10),
                Description = "Write T-SQL stored procedures, tune queries and support reporting." }
    ];

    private readonly ConcurrentBag<JobApplication> _applications = new();

    public IEnumerable<Job> Search(string? keyword, string? location)
    {
        var query = _jobs.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(j =>
                j.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                j.Company.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                j.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(location))
            query = query.Where(j => j.Location.Contains(location, StringComparison.OrdinalIgnoreCase));

        return query.OrderByDescending(j => j.PostedOn);
    }

    public Job? GetById(int id) => _jobs.FirstOrDefault(j => j.Id == id);

    public void AddApplication(JobApplication application)
    {
        application.SubmittedOn = DateTime.UtcNow;
        _applications.Add(application);
    }

    public int ApplicationCount(int jobId) => _applications.Count(a => a.JobId == jobId);
}
