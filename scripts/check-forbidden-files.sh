#!/usr/bin/env bash
# Fails when a tracked (or staged) file may contain real fiscal data or secrets.
# Runs in CI and as a pre-commit hook. Anonymized test fixtures are allowed
# only under backend/test/fixtures/.
set -euo pipefail

forbidden='\.(pfx|p12|pem|key|cer|crt|xml|pdf|db|sqlite|sqlite3|log|csv|xlsx)$|(^|/)\.env($|\.)'
allowed='^backend/test/fixtures/|(^|/)\.env\.example$'

if [[ "${1:-}" == "--staged" ]]; then
  files=$(git diff --cached --name-only --diff-filter=ACMR)
else
  files=$(git ls-files)
fi

violations=$(printf '%s\n' "$files" | grep -E "$forbidden" | grep -Ev "$allowed" || true)

if [[ -n "$violations" ]]; then
  echo "Blocked: these files may contain certificates, secrets or real fiscal data:"
  printf '  %s\n' $violations
  echo "Keep real invoices, certificates and databases outside the repository (see SECURITY.md)."
  exit 1
fi

echo "No forbidden files found."
