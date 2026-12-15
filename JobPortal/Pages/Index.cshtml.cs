using JobPortal.Models;
using JobPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobPortal.Pages;

public class IndexModel(JobRepository repo) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Keyword { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Location { get; set; }

    public List<Job> Jobs { get; private set; } = [];

    public void OnGet()
    {
        Jobs = repo.Search(Keyword, Location).ToList();
    }
}
