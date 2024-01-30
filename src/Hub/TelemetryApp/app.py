from flask import Flask, request, jsonify

import helpers
from services.telemetry_service import TelemetryService

app = Flask(__name__)

telemetry_data = TelemetryService.load()


@app.route('/api/Telemetry', methods=['POST'])
def telemetry_endpoint():
    data = request.get_json()
    data["RemoteIP"] = request.environ.get('HTTP_X_FORWARDED_FOR', request.remote_addr)
    TelemetryService.update(data)

    return jsonify({})


@app.route('/stats', methods=['GET'])
def stats():
    data = TelemetryService.get()

    return jsonify(data)
