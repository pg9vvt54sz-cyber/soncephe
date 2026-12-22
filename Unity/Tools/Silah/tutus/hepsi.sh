cd /tmp/claude-0/s/063057783081/scratchpad/silah; export OMP_NUM_THREADS=1
for n in M1911 R870 KSR29 M16 Bicak ElBombasi; do echo Erkek $n; done > isler.txt
for k in Askim Tererist; do for n in AKM M416 M1911 R870 KSR29 M16 M60 VZ61 Bicak ElBombasi; do echo $k $n; done; done >> isler.txt
xargs -P 3 -L 1 ../tut/bin/python uret.py < isler.txt > hepsi.log 2>&1
