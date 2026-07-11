import json
import os
from pathlib import Path

import numpy as np
import torch
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
from transformers import AutoModelForSequenceClassification, AutoTokenizer


ASPECTS = ["Promo", "Payment", "Experience"]
DEFAULT_MODEL_DIR = os.environ.get(
    "TNL_MODEL_DIR",
    r"C:\Users\YEO\Downloads\TNL_Stable_V2_Ready_To_Use_Deployment\model",
)


def clean_text(text):
    return " ".join(str(text).split())


def aspect_input(review, aspect):
    return f"Review: {review}\nAspect: {aspect.lower()}"


def title_label(label):
    label = str(label).replace("_", " ").strip().lower()
    if label == "not mentioned":
        return "Not Mentioned"
    return label.title()


def id2label_from_config(model, fallback):
    config_map = getattr(model.config, "id2label", None) or {}
    if config_map:
        return {int(k): str(v) for k, v in config_map.items()}
    return fallback


def softmax_predict(model, tokenizer, texts, device, max_length=256):
    encoded = tokenizer(
        list(texts),
        truncation=True,
        padding=True,
        max_length=max_length,
        return_tensors="pt",
    )
    encoded = {key: value.to(device) for key, value in encoded.items()}
    with torch.no_grad():
        logits = model(**encoded).logits
    return torch.softmax(logits, dim=1).detach().cpu().numpy()


class StableV2Predictor:
    def __init__(self, model_dir=DEFAULT_MODEL_DIR, threshold=None, max_length=256):
        self.model_dir = Path(model_dir)
        self.max_length = max_length
        self.device = torch.device("cuda" if torch.cuda.is_available() else "cpu")

        self.overall_dir = self.model_dir / "overall" / "best_model"
        self.mention_dir = self.model_dir / "mention" / "best_model"
        self.specific_dir = self.model_dir / "specific" / "best_model"
        self._validate_paths()

        self.overall_tokenizer = AutoTokenizer.from_pretrained(self.overall_dir)
        self.overall_model = AutoModelForSequenceClassification.from_pretrained(self.overall_dir).to(self.device)
        self.overall_model.eval()

        self.mention_tokenizer = AutoTokenizer.from_pretrained(self.mention_dir)
        self.mention_model = AutoModelForSequenceClassification.from_pretrained(self.mention_dir).to(self.device)
        self.mention_model.eval()

        self.specific_tokenizer = AutoTokenizer.from_pretrained(self.specific_dir)
        self.specific_model = AutoModelForSequenceClassification.from_pretrained(self.specific_dir).to(self.device)
        self.specific_model.eval()

        self.overall_id2label = id2label_from_config(self.overall_model, {0: "negative", 1: "neutral", 2: "positive"})
        self.mention_id2label = id2label_from_config(self.mention_model, {0: "not_mentioned", 1: "mentioned"})
        self.specific_id2label = id2label_from_config(self.specific_model, {0: "negative", 1: "neutral", 2: "positive"})
        self.threshold = float(threshold) if threshold is not None else self._load_threshold()

    def _validate_paths(self):
        missing = [str(path) for path in [self.overall_dir, self.mention_dir, self.specific_dir] if not path.exists()]
        if missing:
            raise FileNotFoundError("Missing checkpoint folder(s): " + ", ".join(missing))

    def _load_threshold(self):
        env_value = os.environ.get("MENTION_THRESHOLD")
        if env_value:
            return float(env_value)
        metrics_path = self.model_dir / "metrics.json"
        if metrics_path.exists():
            with metrics_path.open("r", encoding="utf-8") as file:
                metrics = json.load(file)
            value = metrics.get("mention_threshold_tuning", {}).get("best_threshold")
            if value is not None:
                return float(value)
        return 0.40

    def predict_one(self, review):
        review = clean_text(review)
        if not review:
            raise ValueError("Review text is empty.")

        overall_probs = softmax_predict(self.overall_model, self.overall_tokenizer, [review], self.device, self.max_length)[0]
        overall_id = int(np.argmax(overall_probs))
        overall_label = title_label(self.overall_id2label[overall_id])

        aspect_texts = [aspect_input(review, aspect) for aspect in ASPECTS]
        mention_probs_all = softmax_predict(self.mention_model, self.mention_tokenizer, aspect_texts, self.device, self.max_length)
        specific_probs_all = softmax_predict(self.specific_model, self.specific_tokenizer, aspect_texts, self.device, self.max_length)

        result = {
            "review": review,
            "overall_sentiment": overall_label,
            "overall_confidence": float(overall_probs[overall_id]),
            "mention_threshold": self.threshold,
        }

        for i, aspect in enumerate(ASPECTS):
            mention_probs = mention_probs_all[i]
            mentioned_prob = float(mention_probs[1])
            result[f"{aspect}_mention_probability"] = mentioned_prob

            if mentioned_prob >= self.threshold:
                sentiment_probs = specific_probs_all[i]
                sentiment_id = int(np.argmax(sentiment_probs))
                result[aspect] = title_label(self.specific_id2label[sentiment_id])
                result[f"{aspect}_sentiment_probability"] = float(sentiment_probs[sentiment_id])
            else:
                result[aspect] = "Not Mentioned"
                result[f"{aspect}_sentiment_probability"] = 0.0

        return result


class PredictRequest(BaseModel):
    review: str


app = FastAPI(title="MY Campaign Sentiment Stable V2 Model API")
predictor = None
startup_error = None


@app.on_event("startup")
def load_model():
    global predictor, startup_error
    try:
        predictor = StableV2Predictor()
    except Exception as exc:
        startup_error = str(exc)


@app.get("/health")
def health():
    return {
        "online": predictor is not None,
        "model_dir": DEFAULT_MODEL_DIR,
        "error": startup_error,
    }


@app.post("/predict")
def predict(request: PredictRequest):
    if predictor is None:
        raise HTTPException(status_code=503, detail=startup_error or "Model is not loaded.")
    try:
        return predictor.predict_one(request.review)
    except Exception as exc:
        raise HTTPException(status_code=400, detail=str(exc)) from exc


if __name__ == "__main__":
    import uvicorn

    uvicorn.run(app, host="127.0.0.1", port=8000)

