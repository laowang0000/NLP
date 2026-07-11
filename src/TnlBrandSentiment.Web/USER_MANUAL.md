# MY Campaign Sentiment User Manual

## 1. System Overview

**MY Campaign Sentiment** is a web-based NLP prototype for Malaysia brand campaign sentiment analysis. The system supports overall sentiment prediction and aspect-based sentiment analysis for three campaign aspects:

- **Promo**
- **Payment**
- **Experience**

The application contains two main parts:

1. **Razor Web Frontend**  
   A C# ASP.NET Core MVC web application used by users to upload CSV files, analyze single reviews, browse the dataset, inspect ABSA insights, view evaluation metrics, and check API connection status.

2. **Python Model API**  
   A FastAPI backend that loads the trained Stable V2 three-stage RoBERTa model and returns prediction results to the Razor frontend.

The system is designed for academic demonstration, dataset inspection, and live sentiment prediction.

## 2. Project Structure

Main source code folder after extraction:

```text
TNL6323_MYCampaignSentiment_WebApp_Source_[timestamp]/
```

Important folders and files:

```text
TNL6323_MYCampaignSentiment_WebApp_Source_[timestamp]/
|-- Controllers/                 # ASP.NET MVC controllers
|-- Models/                      # View models and dataset models
|-- Services/                    # CSV loading and model API services
|-- Views/                       # Razor UI pages
|-- wwwroot/                     # CSS and JavaScript files
|-- Data/                        # Dataset CSV files
|-- results_summary/             # Model evaluation metric summary
|-- python_api/
|   |-- api.py                   # FastAPI prediction API
|   `-- requirements.txt         # Python dependencies
|-- appsettings.json             # Model API base URL configuration
|-- BrandPulseRazor.csproj       # ASP.NET Core project file
`-- Program.cs                   # Web application startup file
```

## 3. Requirements

Before running the system, install the following:

- **.NET SDK 9.0** or compatible version
- **Python 3.10 or above**
- Trained RoBERTa model checkpoint folder
- Internet access is recommended for the first dependency installation

Python packages required by the model API:

```text
fastapi
uvicorn
torch
transformers
numpy
pydantic
```

These packages are listed in:

```text
python_api/requirements.txt
```

## 4. Model Folder Requirement

The Python API expects the model folder to contain three trained model components:

```text
model/
|-- overall/
|   `-- best_model/
|-- mention/
|   `-- best_model/
`-- specific/
    `-- best_model/
```

By default, the API looks for the model in:

```text
C:\Users\YEO\Downloads\TNL_Stable_V2_Ready_To_Use_Deployment\model
```

If the model is stored somewhere else, set the `TNL_MODEL_DIR` environment variable before starting the API.

Example:

```powershell
$env:TNL_MODEL_DIR = "C:\Path\To\Your\Model"
```

## 5. Installation Steps

### Step 1: Open the Project Folder

Open PowerShell and go to the extracted source code folder:

```powershell
cd "C:\Path\To\TNL6323_MYCampaignSentiment_WebApp_Source_[timestamp]"
```

### Step 2: Install Python API Dependencies

Run:

```powershell
python -m pip install -r python_api\requirements.txt
```

If the command does not work, use the full Python path installed on the machine.

### Step 3: Restore and Build the Razor Web App

Run:

```powershell
dotnet restore
dotnet build
```

If the project builds successfully, the web application is ready to run.

## 6. Running the System

The system needs two terminals:

- Terminal 1: Python Model API
- Terminal 2: Razor Web Frontend

### Terminal 1: Start the Model API

```powershell
cd "C:\Path\To\TNL6323_MYCampaignSentiment_WebApp_Source_[timestamp]"
python python_api\api.py
```

If the submitted zip is extracted to another location, replace the `cd` path with the extracted source code folder path.

The API should run at:

```text
http://127.0.0.1:8000
```

To check whether the API is online, open:

```text
http://127.0.0.1:8000/health
```

Expected result:

```json
{
  "online": true,
  "model_dir": "...",
  "error": null
}
```

### Terminal 2: Start the Razor Web App

```powershell
cd "C:\Path\To\TNL6323_MYCampaignSentiment_WebApp_Source_[timestamp]"
dotnet run --urls http://127.0.0.1:5077
```

If the submitted zip is extracted to another location, replace the `cd` path with the extracted source code folder path.

Open the web application in a browser:

```text
http://127.0.0.1:5077
```

## 7. Web Application Pages

### 7.1 Overview

The Overview page gives a quick summary of the project dataset and system status.

Users can see:

- Total number of reviews
- Overall sentiment distribution
- Dataset balance
- ABSA aspect availability
- Shortcut links to major system pages

This page is useful for quickly understanding the dataset before deeper analysis.

### 7.2 Analyze Review

The Analyze Review page provides two separate prediction modes.

#### Mode 1: Single Review Analysis

Use this mode to test one customer review or campaign reaction.

Steps:

1. Type or paste one review into the **Review text** box.
2. Select the related brand.
3. Select the campaign topic.
4. Click **Analyze Review**.

The system will return:

- Overall sentiment result
- Promo sentiment
- Payment sentiment
- Experience sentiment
- Mention probability and confidence values, if returned by the API

This mode is useful for live prediction testing.

#### Mode 2: CSV Batch Analysis

Use this mode to analyze many reviews at once.

Steps:

1. Click **Choose a CSV file**.
2. Upload a CSV file.
3. Click **Upload & Analyze CSV**.

Accepted review text column names:

```text
Review
comment_text
text
```

The result panel will show:

- Overall sentiment result for the uploaded CSV
- Aspect-based result for Promo, Payment, and Experience
- Positive, neutral, negative, and not-mentioned counts

The CSV upload function is separated from the single review input. Uploading a CSV will not overwrite the single review text box.

### 7.3 Dataset Explorer

The Dataset Explorer page is used to inspect the prepared project dataset.

Users can:

- View review text
- View overall sentiment labels
- View brand names
- View campaign topics
- View platform/source availability
- Search by keyword
- Filter by sentiment
- Filter by brand

This page supports dataset checking and preprocessing verification. It helps confirm whether the dataset is relevant, clean, and suitable for model training and evaluation.

### 7.4 ABSA Insights

The ABSA Insights page visualizes aspect-based sentiment analysis results.

The three aspects are:

- Promo
- Payment
- Experience

For each aspect, the page shows:

- Mentioned count
- Not mentioned count
- Positive count
- Neutral count
- Negative count

This page helps users understand which campaign aspect causes positive or negative reactions.

Example:

- A review may be positive overall but negative toward payment.
- A review may like the promo but dislike the user experience.

### 7.5 Admin Dashboard

The Admin Dashboard summarizes system and model evaluation information.

It includes:

- Dataset size
- Overall label balance
- Available ABSA aspects
- Model API status
- Evaluation metrics such as accuracy and F1 score
- Dataset split and readiness checks

This page is useful for presenting model performance and project readiness.

### 7.6 Settings & API

The Settings & API page is used to check whether the Razor frontend can connect to the Python prediction API.

Default API base URL:

```text
http://127.0.0.1:8000
```

Click **Test connection** to check the API status.

The page tests:

```text
GET /health
```

The prediction endpoint is:

```text
POST /predict
```

The `/predict` endpoint should not be tested using a normal browser GET request because it only accepts POST requests with review text.

## 8. API Usage

### Health Check

Endpoint:

```text
GET http://127.0.0.1:8000/health
```

Purpose:

Checks whether the model API is running and whether the model was loaded successfully.

### Single Prediction

Endpoint:

```text
POST http://127.0.0.1:8000/predict
```

Request body:

```json
{
  "review": "The voucher was useful, but the payment process was confusing."
}
```

Example response:

```json
{
  "review": "The voucher was useful, but the payment process was confusing.",
  "overall_sentiment": "Neutral",
  "overall_confidence": 0.82,
  "mention_threshold": 0.4,
  "Promo": "Positive",
  "Promo_mention_probability": 0.91,
  "Promo_sentiment_probability": 0.78,
  "Payment": "Negative",
  "Payment_mention_probability": 0.88,
  "Payment_sentiment_probability": 0.73,
  "Experience": "Not Mentioned",
  "Experience_mention_probability": 0.21,
  "Experience_sentiment_probability": 0.0
}
```

## 9. Dataset Format

For CSV upload, the minimum required column is one review text column:

```text
Review
```

Alternative accepted names:

```text
comment_text
text
```

Recommended full CSV format:

```text
ID,Review,Brand,Campaign,Overall Sentiment,Promo,Payment,Experience
```

Example:

```csv
ID,Review,Brand,Campaign,Overall Sentiment,Promo,Payment,Experience
1,"The cashback offer is useful and easy to redeem.",Grab,"cashback promo",Positive,Positive,Not Mentioned,Positive
2,"The voucher looks good but the payment step is confusing.",Shopee,"voucher campaign",Negative,Positive,Negative,Negative
```

## 10. Troubleshooting

### Problem: Web app opens but prediction does not work

Possible reason:

The Python model API is not running.

Solution:

Start the API:

```powershell
python python_api\api.py
```

Then go to **Settings & API** and click **Test connection**.

### Problem: Settings page shows "Not Connected"

Possible reasons:

- API is not running.
- Wrong API base URL.
- Model failed to load.

Solutions:

1. Open:

```text
http://127.0.0.1:8000/health
```

2. Check whether `"online"` is `true`.
3. If there is an error, confirm the model folder path is correct.

### Problem: Browser shows "405 Method Not Allowed" for `/predict`

Reason:

`/predict` only accepts POST requests.

Solution:

Use the web app Analyze Review page or send a POST request with JSON review text.

### Problem: Model checkpoint folders are missing

Reason:

The API cannot find:

```text
overall/best_model
mention/best_model
specific/best_model
```

Solution:

Set the correct model folder:

```powershell
$env:TNL_MODEL_DIR = "C:\Path\To\Your\Model"
python python_api\api.py
```

### Problem: Razor build fails because files are locked

Reason:

The web app may already be running in another terminal.

Solution:

Stop the running web app with `Ctrl + C`, then run:

```powershell
dotnet build
```

### Problem: Uploaded CSV is rejected

Possible reasons:

- File is not `.csv`.
- File size is larger than 10 MB.
- Missing review text column.

Solution:

Make sure the CSV contains at least one of these columns:

```text
Review
comment_text
text
```

## 11. Recommended Demonstration Flow

For a short presentation, use this order:

1. Open **Overview** to introduce the system and dataset.
2. Open **Analyze Review** and test one single review.
3. Upload a CSV file and show batch analysis results.
4. Open **Dataset Explorer** to explain preprocessing and dataset inspection.
5. Open **ABSA Insights** to show Promo, Payment, and Experience analysis.
6. Open **Admin Dashboard** to show evaluation metrics.
7. Open **Settings & API** to show backend connection status.

## 12. Shutdown Instructions

To stop the system:

1. Go to the Razor frontend terminal and press:

```text
Ctrl + C
```

2. Go to the Python API terminal and press:

```text
Ctrl + C
```

Both services will stop safely.
