# Incident review

| | |
|---|---|
| What did the schools notice? | Schools 200-240 got HTTP 500 |
| First sign, with the time | Alert 19:51Z, 3 min after swap |
| The change behind it: version and commit | v8.1.0 (01384e8) driver patch |
| The evidence: a query, a trace or a comparison | KQL 15.8% failed; ForSchool |
| What stopped the trouble, and who approved it | Swap back to 8.0.0 (Hana) |
| Minutes from the first sign to the repair | 34 min wall (12.5 min active) |

## So that the next one cannot happen

| Why did no test, gate or alert stop it? | What we add | Work item | Done |
|---|---|---|---|
| 24 tests checked schools 1-18 | DriverTests for 1-240 | AB#801 | Yes |
| Hardcoded 4 drivers (school/50) | 5 drivers + range guard | AB#801 | Yes |
| Driver notice sent to all 240 | ShowDriver feature flag | AB#801 | Yes |

The review looks for the missing step on the road, never for a guilty person.
It is closed when the last row is done, and not when the site is back.
