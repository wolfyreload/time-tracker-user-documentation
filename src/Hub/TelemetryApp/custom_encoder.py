import json

from endpoint_information import EndpointInformation
from instance_information import InstanceInformation


class CustomEncoder(json.JSONEncoder):
    def default(self, obj):
        if isinstance(obj, InstanceInformation):
            return obj.__dict__
        if isinstance(obj, EndpointInformation):
            return obj.__dict__
        return super().default(obj)


class CustomDecoder(json.JSONDecoder):
    def __init__(self, *args, **kwargs):
        json.JSONDecoder.__init__(self, object_hook=self.object_hook, *args, **kwargs)

    def object_hook(self, dct):
        if 'mac_address' in dct:
            instance_information = InstanceInformation(dct['mac_address'], dct['time_zone_name'])
            for endpoint in dct['endpoint_information']:
                instance_information.endpoint_information.append(endpoint)
            return instance_information
        if 'path' in dct:
            endpoint_information = EndpointInformation(dct['path'], dct['number_of_calls'], dct['first_call_date'],
                                                       dct['last_call_date'])
            return endpoint_information
