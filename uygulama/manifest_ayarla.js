// AndroidManifest.xml: mikrofon ve kulaklık izinleri; uygulama silinince oturum anahtarı yedekten geri gelmesin
const fs = require('fs'), f = process.argv[2]; let s = fs.readFileSync(f, 'utf8');
const ekle = (ara, satir) => { if (!s.includes(ara)) s = s.replace('</manifest>', '    ' + satir + '\n</manifest>'); };
for (const i of ['RECORD_AUDIO', 'MODIFY_AUDIO_SETTINGS', 'BLUETOOTH_CONNECT']) ekle(`android.permission.${i}"`, `<uses-permission android:name="android.permission.${i}" />`);
ekle('android.permission.REQUEST_INSTALL_PACKAGES"', '<uses-permission android:name="android.permission.REQUEST_INSTALL_PACKAGES" />'); // yeni APK için Android'in kurulum ekranını açabilmek
ekle('android.hardware.microphone', '<uses-feature android:name="android.hardware.microphone" android:required="false" />');
s = s.replace('android:allowBackup="true"', 'android:allowBackup="false"');
fs.writeFileSync(f, s);
