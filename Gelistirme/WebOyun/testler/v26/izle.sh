# v26 derlemesini izler; Mac verilmediği için iptal olursa en çok 5 kez yeniden başlatır
R=repos/pg9vvt54sz-cyber/soncephe/actions/runs/51157671269; n=0; an=0
while :; do
  J=$(gh api $R/jobs --jq '.jobs[]|[.name,.status,.conclusion//"-"]|join("|")' 2>/dev/null) || { sleep 60; continue; }
  S=$(gh api $R --jq .status 2>/dev/null)
  [ $an = 0 ] && echo "$J" | grep -q "^android|completed" && { an=1; echo "$J" | grep "^android"; }
  if echo "$J" | grep "^ios" | grep -q "|failure"; then echo "IOS HATA"; echo "$J"; exit 1; fi
  if echo "$J" | grep "^ios" | grep -q "|success"; then echo "IOS TAMAM"; echo "$J"; exit 0; fi
  if [ "$S" = completed ]; then n=$((n+1)); [ $n -gt 5 ] && { echo "MAC BULUNAMADI"; exit 2; }
    sleep 180; gh api -X POST $R/rerun-failed-jobs >/dev/null 2>&1 && echo "yeniden $n $(date +%T)"; sleep 60; fi
  sleep 45
done
