#!/bin/bash
# Sends one event to our own table. The pipeline is already signed in to Azure.
# It reads PLATFORM, NAME, RESULT, COMMIT, PERSON and LINK from the environment.
set -e
jq -n '[env | {Platform: .PLATFORM, Name: .NAME, Result: .RESULT,
  Commit: .COMMIT, Person: .PERSON, Link: .LINK,
  TimeGenerated: (now | todate)}]' > event.json

az rest --method post --url "$EVENTS_ADDRESS" --body @event.json \
  --resource https://monitor.azure.com --headers Content-Type=application/json
echo "Sent: $PLATFORM, $NAME, $RESULT"
