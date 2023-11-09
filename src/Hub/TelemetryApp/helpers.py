import json
import os

from custom_encoder import CustomEncoder
from custom_decoder import CustomDecoder
from instance_information import InstanceInformation


def write_telemetry_data_to_disk(data: InstanceInformation):
    try:
        json_string = json.dumps(data, cls=CustomEncoder, indent=2)
        with open(f"{data.mac_address}.json", "w") as file_handle:
            file_handle.write(json_string)
    except Exception as ex:
        print(ex)


def load_telemetry_data_from_disk():
    telemetry_data = {}
    json_files = [f for f in os.listdir("./") if f.endswith('.json')]
    for json_file in json_files:
        file_path = os.path.join("./", json_file)

        with open(file_path, 'r') as file_handler:
            json_string = file_handler.read()
            # Load JSON content
            json_data = json.loads(json_string, cls=CustomDecoder)
            telemetry_data[json_data.mac_address] = json_data

    return telemetry_data
