from app import app
from services.telemetry_service import TelemetryService

if __name__ == '__main__':
    TelemetryService.load()
    app.run(debug=True, port=5001)
