#!/usr/bin/env bash
set -euo pipefail

project="$(dirname "$0")/CityReportServer/src/CityReport.API"

random_secret() {
  head -c 48 /dev/urandom | base64 | tr -d '\n'
}

random_password() {
  printf 'Aa1!%s' "$(head -c 12 /dev/urandom | base64 | tr '+/=' 'xyz')"
}

dotnet user-secrets init --project "$project" >/dev/null
dotnet user-secrets set "Jwt:Secret" "$(random_secret)" --project "$project"
dotnet user-secrets set "Seed:Admin:Password" "$(random_password)" --project "$project"
dotnet user-secrets set "Seed:User:Password" "$(random_password)" --project "$project"

echo "Secrets saved. Run 'dotnet user-secrets list --project $project' to read them."
