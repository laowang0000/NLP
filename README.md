# Malaysia Brand Sentiment Razor UI

Handoff-ready ASP.NET Core MVC Razor frontend for a Malaysian brand campaign sentiment and aspect-based sentiment analysis system.

This repository contains only the web UI, its tests, launcher, and required project configuration. It intentionally excludes project datasets, reports, notebooks, trained model files, screenshots, and the legacy Streamlit application.

## Pages

- Home and sentiment distribution
- Analyze Review
- Dataset Explorer with temporary CSV upload and preview
- ABSA Insights and aspect comparison
- Admin Dashboard
- Data Quality
- Settings and API status

## Requirements

- .NET 8 SDK
- Windows, macOS, or Linux

## Run

From the repository root:

```powershell
dotnet run --project src/TnlBrandSentiment.Web/TnlBrandSentiment.Web.csproj --urls http://127.0.0.1:5098
```

Windows users can also run:

```powershell
.\start-razor-app.bat
```

Open `http://127.0.0.1:5098`.

When no project CSV is present, the site starts safely with a small, clearly labelled demo dataset so every page remains reproducible after cloning.

## CSV Upload

Dataset Explorer accepts `.csv` files up to 10 MB. A file must contain one of these review columns:

- `Review`
- `comment_text`
- `text`

Available overall sentiment and aspect columns are detected automatically. Uploaded files are processed in memory for the current request and do not overwrite local project files.

## LLM / Model Integration

The current Analyze Review page uses a clearly labelled demo prediction service. Replace or extend `Services/DemoPredictionService.cs`, or add an HTTP model client, while preserving the `AnalyzeResult` response model used by the Razor views.

Useful integration points:

- `Controllers/AnalyzeController.cs` - receives review input
- `Services/DemoPredictionService.cs` - temporary prediction implementation
- `Models/DashboardModels.cs` - UI-facing result contracts
- `Services/CsvDatasetService.cs` - CSV parsing and dashboard summaries
- `Views/Analyze/Index.cshtml` - prediction result rendering
- `Views/Settings/Index.cshtml` - API status interface

## Tests

```powershell
dotnet run --project tests/TnlBrandSentiment.Web.Tests/TnlBrandSentiment.Web.Tests.csproj
```

The tests cover the demo fallback, CSV loading, uploaded CSV summaries, Trust-label preservation, and invalid upload rejection.
