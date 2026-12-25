c=$1; k=${c%_*}; f=bvh/$c.bvh; [ -s $f ] && exit; u=https://raw.githubusercontent.com/una-dinosauria/cmu-mocap/master/data/$(printf %03d $((10#$k)))/$c.bvh
h=$(curl -s -m 60 -o $f.t -w '%{http_code}' $u); if [ "$h" = 200 ]; then mv $f.t $f; echo "$c $(stat -c %s $f)"; else rm -f $f.t; echo "$c YOK $h"; fi
