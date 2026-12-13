# The same check as guard.sh, for Windows.

$request = [Console]::In.ReadToEnd().Replace('\\', '/').Replace('\"', '"')
$locked = '(src/Larkfield\.Allergens|\.github/hooks)'

function Deny($reason) {
  @{ permissionDecision = "deny"; permissionDecisionReason = $reason } |
    ConvertTo-Json -Compress
  exit 0
}

# A command: it never pushes, and it stays out of the locked folders.
if ($request -match '"command": ?".*git( -[^ ]+( [^ ]+)?)* push') {
  Deny "Only a person pushes code."
}

if ($request -match ('"command": ?".*' + $locked)) {
  Deny "Only a person changes this folder. Read it with the view tool."
}

# An edit: look at the file it changes, not at the text inside it.
$edit = '"path": ?"[^"]*' + $locked
$patch = '(Add|Update|Delete) File: [^ ]*' + $locked

if ($request -match $edit -or $request -match $patch) {
  Deny "Only a person changes this folder."
}
