import json

from endpoint_information import EndpointInformation
from instance_information import InstanceInformation


class CustomDecoder(json.JSONDecoder):
    def __init__(self, *args, **kwargs):
        json.JSONDecoder.__init__(self, object_hook=self.object_hook, *args, **kwargs)

    def object_hook(self, dct):
        if 'mac_address' in dct:
            instance_information = InstanceInformation(**dct)
            return instance_information
        if 'path' in dct:
            endpoint_information = EndpointInformation(**dct)
            return endpoint_information
