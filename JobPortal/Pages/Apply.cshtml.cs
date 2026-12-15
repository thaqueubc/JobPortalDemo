using JobPortal.Models;
using JobPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobPortal.Pages;

public class ApplyModel(JobRepository repo, ILogger<ApplyModel> logger) : PageModel
{
    public Job Job { get; private set; } = default!;

    [BindProperty]
    public JobApplication Application { get; set; } = new();

    public bool Submitted { get; private set; }

    public IActionResult OnGet(int id)
    {
        var job = repo.GetById(id);
        if (job is null) return NotFound();

        Job = job;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        var job = repo.GetById(id);
        if (job is null) return NotFound();
        Job = job;

        if (!ModelState.IsValid) return Page();

        Application.JobId = id;
        repo.AddApplication(Application);

        // Shows up in Azure App Service log stream / Application Insights.
        logger.LogInformation("New application for job {JobId} from {Email}", id, Application.Email);

        Submitted = true;
        return Page();
    }
}
