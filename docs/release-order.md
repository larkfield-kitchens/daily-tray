# Which part goes first

```mermaid
flowchart LR
  database[1. Database] --> api[2. API] --> site[3. Site]
```

| Part | Why here | The proof before the next part |
|---|---|---|
| Database | The API needs the tables | The list of changes is complete |
| API | The site needs its answers | `/orders/17` answers |
| Site | Nobody needs it, except the schools | School 1 sees "Contains sesame" |

Each part must also work with the version before it, because for a few minutes
old and new run together. Waiting thirty seconds is not a proof.

The very first time, the order counts for the settings too: create the parts,
release them, and only then set `askApi` to true in `infra/production.bicepparam`.
