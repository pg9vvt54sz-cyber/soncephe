# kosu.sh <ad> <etiket> <sunucu> <kapı>: çıktıda tekrar eden sayfa hataları teke iner
cd /tmp/claude-0/s/063057783081/scratchpad; v26/kos.sh 220 $PWD/v30/t/uzak.cjs $1 $2 $3 $4 2>&1 | grep -v "^    at\|KHR_par" | cut -c1-300 | awk '!g[$0]++' > v30/log/uzak_$2.txt
