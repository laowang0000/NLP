# MY Campaign Sentiment Razor Frontend

Razor frontend for the TNL6323 Stable V2 Malaysia brand campaign ABSA system.

## Run model API

```powershell
cd C:\Users\YEO\OneDrive\Documents\TNL\BrandPulseRazor
python -m pip install -r python_api\requirements.txt
python python_api\api.py
```

The API runs at `http://127.0.0.1:8000`.

## Run Razor frontend

```powershell
cd C:\Users\YEO\OneDrive\Documents\TNL\BrandPulseRazor
$env:DOTNET_CLI_HOME = "C:\Users\YEO\OneDrive\Documents\TNL\.dotnet_home"
dotnet run --urls http://127.0.0.1:5077
```

Open `http://127.0.0.1:5077`.

