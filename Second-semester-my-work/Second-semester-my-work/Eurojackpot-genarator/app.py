from flask import Flask, request, jsonify, render_template
import random
from Eorojack import compute_seed_extended, load_history, generate_with_prefs

app = Flask(__name__)

@app.route("/generate", methods=["POST"])
def generate():
    try:
        payload = request.get_json() or {}
        prefs = payload.get("prefs", {})
        n = int(payload.get("n", 1))
        # quick reproducible option: seed global RNG (not per-request isolated)
        if payload.get("seed"):
            seed = compute_seed_extended(**payload["seed"])
            random.seed(seed)
        history = load_history()
        generated = set()
        results = []
        for _ in range(n):
            mains, euros = generate_with_prefs(generated, prefs, history)
            results.append({"main": mains, "euro": euros})
        return jsonify(results)
    except Exception as exc:
        import traceback
        traceback.print_exc()
        return jsonify({"error": "internal server error", "message": str(exc)}), 500

@app.route("/test")
def test():
    return render_template('test.html')

@app.route("/")
def index():
    return "Eurojackpot generator API. POST /generate with JSON {\"n\":1, \"prefs\":{...}}"

@app.route("/generate", methods=["GET"])
def generate_help():
    return ("/generate accepts POST with JSON body. Example:\n"
            "POST /generate {\"n\":1, \"prefs\":{\"favorites\":[7,13]}, \"seed\":{\"bday\":\"01-02-1990\",\"lucky\":\"7\"}}" )

if __name__ == "__main__":
    app.run(debug=True, port=5001)