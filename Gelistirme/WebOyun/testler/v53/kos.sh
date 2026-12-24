#!/bin/bash
# K denemesi arka planda: kos.sh <günlük adı> <betik> [arg...]
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v53/t; n=$1; shift; setsid nohup $S/v51/tar.sh timeout 600 node "$@" > $S/v53/log/$n.log 2>&1 &
