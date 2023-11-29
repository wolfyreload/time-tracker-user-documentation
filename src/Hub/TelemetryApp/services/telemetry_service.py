import helpers
from instance_information import InstanceInformation


class TelemetryService:
    telemetry_data = {}

    @classmethod
    def update(cls, data):
        mac_address = data.get('MacAddress')
        time_zone_name = data.get('TimeZoneName')
        controller_path = data.get('ControllerPath')

        if mac_address not in cls.telemetry_data:
            cls.telemetry_data[mac_address] = InstanceInformation(mac_address, time_zone_name)

        cls.telemetry_data[mac_address].log_data(controller_path)

        helpers.write_telemetry_data_to_disk(cls.telemetry_data[mac_address])

    @classmethod
    def get(cls):
        results = []
        for key in cls.telemetry_data:
            db_item = cls.telemetry_data[key]
            row = {
                "mac_address": db_item.mac_address,
                "time_zone_name": db_item.time_zone_name
            }
            results.append(row)
        return results

    @classmethod
    def load(cls):
        cls.telemetry_data = helpers.load_telemetry_data_from_disk()
