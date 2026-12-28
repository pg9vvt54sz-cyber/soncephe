#!/bin/bash
# bir modeli üretir: yap.sh tac <python> <referans klasörü>; MO = meshoptimizer'ın bulunduğu klasör
cd "$(dirname "$0")" && "$2" "$1.py" ../../../web/img/rp "$3"
