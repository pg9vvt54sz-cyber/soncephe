#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
site=/etc/caddy/soncephe.caddy
unit=/etc/systemd/system/soncephe-ipa.service
app=/opt/soncephe-ipa
test "$(id -u)" = 0
test -f relay.py
test ! -e "$unit" && test ! -e "$app" || { echo 'Mevcut kurulum var, duruldu'; exit 1; }
if ss -lntH 'sport = :18947' | grep -q .; then echo 'Port dolu'; exit 1; fi
test "$(grep -Ec '^agsohbet\.app[[:space:]]*\{[[:space:]]*$' "$site")" = 1
if grep -q ipa-transfer "$site"; then exit 1; fi
validate(){ caddy validate --config /etc/caddy/Caddyfile >/dev/null; }
validate
backup=$(mktemp /root/soncephe-caddy.XXXXXX)
cp -p "$site" "$backup"
echo "Yedek $backup"
changed=0
rollback(){
  if [ "$changed" = 1 ]; then
    cp -p "$backup" "$site"
    systemctl reload caddy || { echo "Caddy geri yüklemesini kontrol edin"; return 1; }
  fi
  systemctl disable --now soncephe-ipa.service 2>/dev/null || true
  echo 'Kurulum tamamlanmadı'
}
trap rollback EXIT
mkdir -m 755 "$app"
install -m 644 relay.py "$app/relay.py"
(umask 077
python3 -c 'import secrets;print("SC_VPS_TOKEN="+secrets.token_hex(32))' > "$app/key")
cat > "$unit" <<'UNIT'
[Unit]
Description=Son Cephe IPA relay
After=network.target
[Service]
DynamicUser=yes
StateDirectory=soncephe-ipa
StateDirectoryMode=0700
WorkingDirectory=/var/lib/soncephe-ipa
EnvironmentFile=/opt/soncephe-ipa/key
ExecStart=/usr/bin/python3 -I /opt/soncephe-ipa/relay.py
Restart=on-failure
ProtectSystem=strict
ProtectHome=yes
PrivateTmp=yes
NoNewPrivileges=yes
MemoryMax=384M
TasksMax=40
UMask=0077
[Install]
WantedBy=multi-user.target
UNIT
systemctl daemon-reload
systemctl enable --now soncephe-ipa.service
sleep 1
systemctl is-active --quiet soncephe-ipa.service
changed=1
sed -i '/^agsohbet\.app[[:space:]]*{/a\    handle /ipa-transfer/* {\n        reverse_proxy 127.0.0.1:18947\n    }' "$site"
validate
systemctl reload caddy
python3 - <<'PY'
import http.client, secrets
key=open('/opt/soncephe-ipa/key').read().strip().split('=',1)[1]
path='/ipa-transfer/'+secrets.token_hex(32)+'/'
data=secrets.token_bytes(8388611)
def probe(method,suffix,status,body=None,headers=None):
    c=http.client.HTTPSConnection('agsohbet.app',timeout=45)
    c.request(method,path+suffix,body,headers or {})
    r=c.getresponse()
    if r.status!=status: raise RuntimeError('HTTPS HTTP '+str(r.status))
    if method=='GET' and r.read(len(data)+1)!=data: raise RuntimeError('Veri uyuşmadı')
    c.close()
probe('PUT','0/1',403,b'x')
for pos in (0,8388608):
    probe('PUT',str(pos)+'/'+str(len(data)),204,data[pos:pos+8388608],{'Authorization':'Bearer '+key})
probe('GET',str(len(data))+'.zip',200)
print('HTTPS TEST OK')
PY
trap - EXIT
echo 'Kurulum tamamlandı. Anahtarı paylaşmayın.'
