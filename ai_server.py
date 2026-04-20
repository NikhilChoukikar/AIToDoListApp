from transformers import pipeline
from flask import Flask, request, jsonify
from datetime import datetime

app = Flask(__name__)

model = pipeline(
    "text-generation",
    model="TinyLlama/TinyLlama-1.1B-Chat-v1.0"
)

@app.route("/priority", methods=["POST"])
def get_priority():
    data = request.json

    text = (data['title'] + " " + data['description']).lower()

    # 🔥 STEP 1: IMPORTANT KEYWORDS (TOP PRIORITY)
    important_keywords = [
        "hospital", "doctor", "exam", "interview",
        "deadline", "urgent", "meeting", "client"
    ]

    if any(word in text for word in important_keywords):
        return jsonify("High")

    # 🔥 STEP 2: DATE LOGIC
    due_date = datetime.strptime(data['due'], "%Y-%m-%d")
    days_left = (due_date - datetime.now()).days

    if days_left <= 1:
        return jsonify("High")
    elif days_left <= 7:
        return jsonify("Medium")
    elif days_left > 30:
        return jsonify("Low")

    # 🔥 STEP 3: AI FALLBACK
    prompt = f"""
    Classify task priority.

    Task: {data['title']}
    Description: {data['description']}
    Due: {data['due']}

    Return ONLY one word:
    High OR Medium OR Low
    """

    full_output = model(prompt, max_new_tokens=10)[0]['generated_text']
    result = full_output.replace(prompt, "").strip().lower()

    if "high" in result:
        return jsonify("High")
    elif "medium" in result:
        return jsonify("Medium")
    elif "low" in result:
        return jsonify("Low")
    else:
        return jsonify("Medium")
app.run(port=5000)