from datetime import datetime

import helpers
from instance_information import InstanceInformation


class TelemetryService:
    telemetry_data: dict[InstanceInformation] = {}

    @classmethod
    def update(cls, data):
        mac_address = data.get('MacAddress')
        time_zone_name = data.get('TimeZoneName')
        controller_path = data.get('ControllerPath')
        remote_ip = data.get('RemoteIP')
        capture_date = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        if mac_address not in cls.telemetry_data:
            cls.telemetry_data[mac_address] = InstanceInformation(mac_address, time_zone_name, capture_date, remote_ip)

        cls.telemetry_data[mac_address].capture_date = capture_date
        cls.telemetry_data[mac_address].remote_ip = remote_ip

        cls.telemetry_data[mac_address].log_data(controller_path)

        helpers.write_telemetry_data_to_disk(cls.telemetry_data[mac_address])

    @classmethod
    def get(cls):
        results = []
        for key in cls.telemetry_data:
            db_item = cls.telemetry_data[key]
            row = {
                "mac_address": db_item.mac_address,
                "time_zone_name": db_item.time_zone_name,
                "capture_date": db_item.capture_date,
                "remote_ip": db_item.remote_ip
            }
            results.append(row)
        return results

    @classmethod
    def load(cls):
        cls.telemetry_data = helpers.load_telemetry_data_from_disk()
