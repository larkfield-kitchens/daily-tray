# The busiest half hour of the day: 400 orders a minute, 09:30 to 10:00.
# Each virtual user is one school. It looks at its menu, thinks, and orders.

import os
import random
from locust import HttpUser, constant_pacing, task


class School(HttpUser):
    host = os.environ.get("SITE", "http://localhost:5080")

    # Every school does one round in 15 seconds, so 100 schools make
    # 400 orders a minute.
    wait_time = constant_pacing(15)

    @task
    def order_lunch(self):
        school = random.randint(1, 240)
        lunches = random.randint(50, 400)

        self.client.get(f"/?school={school}", name="Open the menu")
        self.client.post("/", {"school": school, "lunches": lunches}, name="Order")
