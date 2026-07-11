using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BrandPulseRazor.Pages;

public class SettingsModel(IConfiguration configuration) : PageModel
{
    public string ApiBaseUrl { get; private set; } = "";

    public void OnGet()
    {
        ApiBaseUrl = configuration["ModelApi:BaseUrl"] ?? "http://127.0.0.1:8000";
    }
}
