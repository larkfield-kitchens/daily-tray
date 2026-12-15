# How we number things

**The allergen package: semantic versioning, like 1.4.2**

| What changed | Next number |
|---|---|
| A mistake was repaired | 1.4.3 |
| Something new, and nothing old breaks | 1.5.0 |
| Programs that use it must change too | 2.0.0 |
| A try-out before the real one | 1.5.0-beta.1 |

Renaming the label "Sesame" is a breaking change: the site looks for that word.

**The app: the number of the release**

A release is a Git tag such as `v5.1.0`. The tag names one exact commit, and the
release pipeline takes the version number from it.

**A build: the date and a counter, like 2026.12.14.3**

This is calendar versioning. It says when something was built, and nothing
about whether an update is safe.
