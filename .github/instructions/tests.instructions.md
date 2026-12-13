---
applyTo: "tests/**/*.cs"
---

# Rules for tests

- Above every test, write one comment line that starts with `// Why:` and says
  in plain words whom the test protects.
- The name of a test is a whole sentence with underscores:
  `A_dish_with_tahini_shows_the_sesame_label`.
- One test checks one thing. Use fixed dates, never `DateTime.Now`.
