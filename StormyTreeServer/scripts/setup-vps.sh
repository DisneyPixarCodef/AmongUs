#!/usr/bin/env bash
# One-shot setup on a fresh Ubuntu/Debian box (free-tier VPS or your own PC).
# Installs Docker + .NET 8 SDK, builds the plugin, opens the ports and starts the server.
#
# Usage: sudo ./scripts/setup-vps.sh <domain>
#   e.g. sudo ./scripts/setup-vps.sh stormy-tree.duckdns.org
set -euo pipefail

DOMAIN="${1:-}"
if [ -z "$DOMAIN" ]; then
    echo "usage: $0 <domain>   (e.g. stormy-tree.duckdns.org)" >&2
    exit 1
fi

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

if ! command -v docker >/dev/null; then
    curl -fsSL https://get.docker.com | sh
fi

if ! command -v dotnet >/dev/null && [ ! -x "$HOME/.dotnet/dotnet" ]; then
    curl -sSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
    bash /tmp/dotnet-install.sh --channel 8.0 --install-dir "$HOME/.dotnet"
    export PATH="$HOME/.dotnet:$PATH"
fi

"$ROOT/scripts/build-plugin.sh"

echo "DOMAIN=$DOMAIN" > "$ROOT/.env"

# Some cloud images (Oracle, AWS) ship a default-DROP iptables policy.
if command -v iptables >/dev/null; then
    iptables -I INPUT -p tcp --dport 80 -j ACCEPT || true
    iptables -I INPUT -p tcp --dport 443 -j ACCEPT || true
    iptables -I INPUT -p udp --dport 22023 -j ACCEPT || true
    command -v netfilter-persistent >/dev/null && netfilter-persistent save || true
fi

docker compose -f "$ROOT/docker-compose.yml" --env-file "$ROOT/.env" up -d

echo
echo "Server starting. Check it with: docker compose logs -f"
"$ROOT/scripts/regioninfo.sh" "$DOMAIN" "Stormy and Tree"
