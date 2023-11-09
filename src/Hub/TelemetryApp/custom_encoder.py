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


