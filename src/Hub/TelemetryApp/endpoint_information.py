from datetime import datetime


class EndpointInformation:
    def __init__(self, path, number_of_calls=None, first_call_date=None, last_call_date=None):
        self.path = path

        if first_call_date is None:
            self.number_of_calls = 1
        else:
            self.number_of_calls = number_of_calls

        if first_call_date is None:
            self.first_call_date = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        else:
            self.first_call_date = first_call_date

        if last_call_date is None:
            self.last_call_date = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        else:
            self.last_call_date = last_call_date

    def increment_count(self):
        self.last_call_date = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        self.number_of_calls = self.number_of_calls + 1
