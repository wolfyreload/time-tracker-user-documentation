import json
import os

from flask import Flask, request, jsonify

import helpers
from custom_encoder import CustomEncoder, CustomDecoder
from endpoint_information import EndpointInformation
from instance_information import InstanceInformation

app = Flask(__name__)

telemetry_data = {}


@app.route('/api/Telemetry', methods=['POST'])
def telemetry_endpoint():
    data = request.get_json()

    mac_address = data.get('MacAddress')
    time_zone_name = data.get('TimeZoneName')
    controller_path = data.get('ControllerPath')

    if mac_address not in telemetry_data:
        telemetry_data[mac_address] = InstanceInformation(mac_address, time_zone_name)

    telemetry_data[mac_address].log_data(controller_path)

    helpers.write_telemetry_data_to_disk(telemetry_data[mac_address])

    return jsonify({})


if __name__ == '__main__':
    helpers.load_telemetry_data_from_disk()
    #app.run(debug=True, port=5001)
    app.run()
