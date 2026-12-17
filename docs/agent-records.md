# The records of our agents

An agent leaves a record only where you turn it on.

| Setting on the computer of the developer | Value |
|---|---|
| `OTEL_EXPORTER_OTLP_ENDPOINT` | `http://localhost:4318` |
| `OTEL_RESOURCE_ATTRIBUTES` | `team.name=kitchen` |

| We keep | We leave out |
|---|---|
| Which agent, which model, which tool | What the person asked |
| When, how long, did it work | What the agent answered |
| How many tokens | What was in the files |

Copilot leaves the private text out by default. The collector removes it a second
time, in case somebody switches it on.

`COPILOT_OTEL_CAPTURE_IDENTITY=true` adds the name of the person. Agree on that
with the team first: it records people, not only agents.
