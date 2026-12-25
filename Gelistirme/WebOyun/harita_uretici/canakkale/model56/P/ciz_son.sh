#!/bin/bash
# ciz.sh <ad> <en> <örnek>
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v56/P; $S/venv/bin/python -W ignore garaj_son.py $PWD/r/$1.png $2 $3 > r/$1.log 2>&1; $S/venv/bin/python birlestir.py r/$1 >> r/$1.log 2>&1; echo BITTI >> r/$1.log
