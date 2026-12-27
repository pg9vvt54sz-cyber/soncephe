#!/usr/bin/env bash
# Tarayıcı testlerinin araçlarını proje içindeki, Git'e girmeyen bir klasöre kurar. Oyuna ve canlı sunucuya dokunmaz.
set -euo pipefail; cd "$(dirname "$0")/.."; A="${SC_TEST_ARAC:-$PWD/Gelistirme/.test-araclari}"; mkdir -p "$A/kitaplik"
npm install --prefix "$A" --no-audit --no-fund --no-save playwright@1.50 ws
PLAYWRIGHT_BROWSERS_PATH="$A/tarayici" "$A/node_modules/.bin/playwright" install chromium-headless-shell
echo "Kuruldu: $A   (tarayıcı eksik kitaplık derse: $A/node_modules/.bin/playwright install-deps chromium)"
