# MY Campaign Sentiment

TNL6323 Malaysia brand campaign sentiment analysis system.

This repository contains the handoff-ready ASP.NET Core MVC Razor web app and the supporting Python FastAPI prediction API for the Stable V2 three-stage RoBERTa model. The system supports:

- Single review sentiment prediction
- CSV batch sentiment analysis
- Dataset browsing and filtering
- Aspect-based sentiment analysis for Promo, Payment, and Experience
- Evaluation metric display
- Model API connection checking

## Repository Layout

```text
.
|-- src/
|   `-- TnlBrandSentiment.Web/
|       |-- Controllers/
|       |-- Data/
|       |-- Models/
|       |-- Services/
|       |-- Views/
|       |-- wwwroot/
|       |-- python_api/
|       |-- results_summary/
|       |-- USER_MANUAL.md
|       `-- USER_MANUAL.docx
|-- tests/
|-- NuGet.Config
|-- start-razor-app.bat
`-- README.md
```

## Requirements

- .NET SDK 9.0 or compatible version
- Python 3.10 or above
- Trained Stable V2 model folder for live prediction

Python dependencies are listed in:

```text
src/TnlBrandSentiment.Web/python_api/requirements.txt
```

## Model Folder

The Python API expects this model structure:

```text
model/
|-- overall/
|   `-- best_model/
|-- mention/
|   `-- best_model/
`-- specific/
    `-- best_model/
```

By default, the API checks:

```text
C:\Users\YEO\Downloads\TNL_Stable_V2_Ready_To_Use_Deployment\model
```

To use another model folder:

```powershell
$env:TNL_MODEL_DIR = "C:\Path\To\Your\Model"
```

## Run the Model API

Open Terminal 1:

```powershell
cd src/TnlBrandSentiment.Web
python -m pip install -r python_api\requirements.txt
python python_api\api.py
```

The API runs at:

```text
http://127.0.0.1:8000
```

Health check:

```text
http://127.0.0.1:8000/health
```

## Run the Razor Web App

Open Terminal 2 from the repository root:

```powershell
dotnet run --project src/TnlBrandSentiment.Web/TnlBrandSentiment.Web.csproj --urls http://127.0.0.1:5077
```

Or on Windows:

```powershell
.\start-razor-app.bat
```

Open:

```text
http://127.0.0.1:5077
```

## Main Pages

- **Overview**: dataset size, balance, sentiment distribution, and quick navigation.
- **Analyze Review**: single review prediction and separate CSV batch analysis.
- **Dataset Explorer**: browse, search, and filter prepared dataset records.
- **ABSA Insights**: Promo, Payment, and Experience sentiment summaries.
- **Admin Dashboard**: dataset readiness and important evaluation metrics.
- **Settings & API**: backend API health check and prediction endpoint information.

## CSV Upload Format

CSV upload accepts one of these review columns:

```text
Review
comment_text
text
```

Recommended format:

```text
ID,Review,Brand,Campaign,Overall Sentiment,Promo,Payment,Experience
```

## User Manual

Detailed installation and usage instructions are available in:

```text
src/TnlBrandSentiment.Web/USER_MANUAL.md
src/TnlBrandSentiment.Web/USER_MANUAL.docx
```

## Notes

Large trained model files are intentionally not committed to this source repository. Keep the model checkpoint folder separately and point the API to it using `TNL_MODEL_DIR` if needed.
