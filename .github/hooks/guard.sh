#!/bin/bash
# Runs before the agent uses a tool. It reads what the agent wants to do, and
# it says no to two things: pushing code, and changing a locked folder.

request=$(tr -d '\\')  # the request as text, without the \ before each quote
locked="(src/Larkfield.Allergens|[.]github/hooks)"
wants() { grep -qE "$1" <<< "$request"; }

deny() {
  echo "{\"permissionDecision\": \"deny\", \"permissionDecisionReason\": \"$1\"}"
  exit 0
}

# A command: it never pushes, and it stays out of the locked folders.
if wants "\"command\": ?\".*git( -[^ ]+( [^ ]+)?)* push"; then
  deny "Only a person pushes code."
fi
if wants "\"command\": ?\".*$locked"; then
  deny "Only a person changes this folder. Read it with the view tool."
fi

# An edit: look at the file it changes, not at the text inside it.
if wants "\"path\": ?\"[^\"]*$locked|(Add|Update|Delete) File: [^ ]*$locked"; then
  deny "Only a person changes this folder."
fi
