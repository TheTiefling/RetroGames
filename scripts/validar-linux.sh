#!/usr/bin/env bash
set -Eeuo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

fail() { printf '\nERRO: %s\n' "$1" >&2; exit 1; }

command -v dotnet >/dev/null 2>&1 || fail '.NET SDK nao encontrado no PATH.'
command -v node >/dev/null 2>&1 || fail 'Node.js nao encontrado no PATH.'
command -v npm >/dev/null 2>&1 || fail 'npm nao encontrado no PATH.'

DOTNET_MAJOR="$(dotnet --version | cut -d. -f1)"
NODE_VERSION="$(node --version | sed 's/^v//')"
NODE_MAJOR="${NODE_VERSION%%.*}"
NODE_MINOR="$(printf '%s' "$NODE_VERSION" | cut -d. -f2)"
[[ "$DOTNET_MAJOR" == "10" ]] || fail "Projeto exige .NET SDK 10; encontrado: $(dotnet --version)."
if [[ "$NODE_MAJOR" -lt 20 ]] || \
   ([[ "$NODE_MAJOR" -eq 20 ]] && [[ "$NODE_MINOR" -lt 19 ]]) || \
   ([[ "$NODE_MAJOR" -eq 21 ]]) || \
   ([[ "$NODE_MAJOR" -eq 22 ]] && [[ "$NODE_MINOR" -lt 12 ]]); then
    fail "Vite 8 exige Node 20.19+ ou Node 22.12+; encontrado: $NODE_VERSION."
fi

printf '\n[1/4] dotnet restore\n'
dotnet restore RetroGames.slnx

printf '\n[2/4] dotnet test\n'
dotnet test RetroGames.slnx --no-restore

printf '\n[3/4] npm ci e lint\n'
pushd retrogames.web >/dev/null
npm ci
npm run lint

printf '\n[4/4] build de producao do frontend\n'
npm run build
popd >/dev/null

printf '\nVALIDACAO AUTOMATIZADA CONCLUIDA. O teste integrado com MySQL e a verificacao visual ainda devem ser executados no ambiente de apresentacao.\n'
