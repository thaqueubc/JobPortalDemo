using JobPortal.Models;
using JobPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobPortal.Pages;

public class DetailsModel(JobRepository repo) : PageModel
{
    public Job Job { get; private set; } = default!;
    public int ApplicationCount { get; private set; }

    public IActionResult OnGet(int id)
    {
        var job = repo.GetById(id);
        if (job is null) return NotFound();

        Job = job;
        ApplicationCount = repo.ApplicationCount(id);
        return Page();
    }
}
