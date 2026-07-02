using TnlBrandSentiment.Web.Services;

var failures = new List<string>();

void Check(string name, bool condition)
{
    if (!condition) failures.Add(name);
}

var isolatedRoot = Path.Combine(Path.GetTempPath(), "TnlBrandSentiment.Web.Tests", Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(isolatedRoot);
var service = new CsvDatasetService(isolatedRoot);
var snapshot = service.Load();

Check("starts with reproducible demo rows when project data is absent", snapshot.IsDemo && snapshot.TotalRows == 3);
Check("labels the fallback source as demo-only", snapshot.DatasetPath.Contains("demo-only", StringComparison.OrdinalIgnoreCase));
Check("keeps demo labels explicitly separate from real results", snapshot.Sentiment.Positive == 1 && snapshot.Sentiment.Neutral == 1 && snapshot.Sentiment.Negative == 1);
Check("exposes demo review rows", snapshot.Records.Count == 3 && !string.IsNullOrWhiteSpace(snapshot.Records[0].Review));

var demo = DemoPredictionService.Analyze("The capped cashback terms are confusing and misleading.");
Check("demo prediction is explicitly labelled", demo.IsDemo);
Check("demo prediction returns all real dataset aspects", demo.Aspects.Select(x => x.Name).SequenceEqual(["Promo", "Payment", "Experience"]));

const string uploadedCsv = "ID,Review,Brand,Campaign,Overall Sentiment,Promo,Trust,Experience\n" +
    "U1,Great cashback campaign,Demo Brand,Cashback,Positive,Positive,Not Mentioned,Positive\n" +
    "U2,The terms feel misleading,Demo Brand,Voucher,Negative,Negative,Negative,Not Mentioned\n";
using var uploadStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(uploadedCsv));
var uploaded = service.LoadUpload(uploadStream, "customer-feedback.csv");
Check("marks user CSV as uploaded data", uploaded.IsUploaded && uploaded.DatasetPath == "customer-feedback.csv");
Check("summarises uploaded sentiment", uploaded.TotalRows == 2 && uploaded.Sentiment.Positive == 1 && uploaded.Sentiment.Negative == 1);
Check("detects uploaded Trust labels without relabelling", uploaded.Aspects.Single(x => x.Name == "Trust").Mentioned == 1);

var invalidUploadRejected = false;
try
{
    using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Brand,Sentiment\nDemo,Positive\n"));
    service.LoadUpload(invalidStream, "invalid.csv");
}
catch (InvalidDataException)
{
    invalidUploadRejected = true;
}
Check("rejects uploads without a review column", invalidUploadRejected);

if (failures.Count > 0)
{
    Console.Error.WriteLine($"FAILED ({failures.Count})");
    foreach (var failure in failures) Console.Error.WriteLine($" - {failure}");
    return 1;
}

Console.WriteLine("PASS: dataset and demo prediction contracts");
return 0;
