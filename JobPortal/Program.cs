using JobPortal.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// In-memory data store (no database needed, keeps Azure deployment simple).
// Singleton so jobs/applications live for the lifetime of the app.
builder.Services.AddSingleton<JobRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

// Simple health check endpoint - handy for Azure App Service "Health check" setting.
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", time = DateTime.UtcNow }));

app.Run();
