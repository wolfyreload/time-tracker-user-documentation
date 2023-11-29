from typing import List

from endpoint_information import EndpointInformation


class InstanceInformation:
    def __init__(self, mac_address: str, time_zone_name, capture_date=None, remote_ip=None, endpoint_information=None):
        self.mac_address = mac_address
        self.time_zone_name = time_zone_name
        self.capture_date = capture_date
        self.remote_ip = remote_ip
        if endpoint_information is None:
            self.endpoint_information: List[EndpointInformation] = []
        else:
            self.endpoint_information = endpoint_information

    def log_data(self, controller_path: str):
        for endpoint in self.endpoint_information:
            if endpoint.path == controller_path:
                endpoint.increment_count()
                return

        self.endpoint_information.append(EndpointInformation(controller_path))
