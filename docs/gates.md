# The quality gate

A change moves on only when every line here is true.

| Rule | Where the answer comes from | When the answer is missing |
|---|---|---|
| Every test passes | The test results of this run | Stop |
| Tests touch at least 80 % of the code | The coverage files of this run | Stop |
| A person approved the change | The pull request | Stop |

- The numbers are checked by `tools/gate.cs`. The approval is checked by the
  rules of the main branch.
- An assistant may read a blocked run and explain it. It never opens the gate.
- A green gate means that these rules are true. It does not mean "no mistakes".
