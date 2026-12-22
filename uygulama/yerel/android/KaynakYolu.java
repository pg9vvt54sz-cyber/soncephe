package com.soncephe.oyun;

import com.getcapacitor.Bridge;
import com.getcapacitor.ProcessedRoute;
import com.getcapacitor.RouteProcessor;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.util.Collections;
import java.util.HashMap;
import java.util.Iterator;
import java.util.Map;
import java.util.regex.Pattern;
import org.json.JSONObject;

/**
 * Oyun dosyasının nereden okunacağını belirler: güncellenmişse uygulamanın kalıcı klasöründen (files/soncephe/depo),
 * değilse APK'nın içinden. Hangi dosyanın güncellendiğini ortak/guncelle.js'nin yazdığı rota.json söyler.
 * Adres: /o/SÜRÜM/yol. Dosya adı içeriğin SHA-256 özeti olduğu için başka bir klasöre çıkılamaz.
 */
public class KaynakYolu implements RouteProcessor {

    private static final Pattern OZET = Pattern.compile("[0-9a-f]{64}");
    private final File kok;
    private volatile Map<String, String> rota = Collections.emptyMap();

    public KaynakYolu(File filesDir) {
        kok = new File(filesDir, "soncephe");
        oku();
    }

    /** Uzantısız adres ya da güncellenmemiş dosya için null. */
    String depoYolu(String istek) {
        if (!istek.startsWith("/o/")) return null;
        int i = istek.indexOf('/', 3);
        if (i < 0) return null;
        String yol = istek.substring(i + 1);
        if (yol.equals("index.html")) oku(); // oyun sayfası açılıyor: açılış ekranı rotayı az önce yazmış olabilir
        if (yol.equals("config.js")) return null; // sunucu adresi hep uygulamanın içindekidir
        String ozet = rota.get(yol);
        if (ozet == null) return null;
        File f = new File(kok, "depo/" + ozet);
        return f.isFile() ? f.getAbsolutePath() : null;
    }

    static String paketYolu(String istek) {
        if (!istek.startsWith("/o/")) return istek;
        int i = istek.indexOf('/', 3);
        return i < 0 ? "/index.html" : "/oyun/" + istek.substring(i + 1);
    }

    @Override
    public ProcessedRoute process(String basePath, String path) {
        ProcessedRoute r = new ProcessedRoute();
        r.setAsset(true);
        r.setIgnoreAssetPath(false);
        String depo = depoYolu(path);
        r.setPath(depo != null ? Bridge.CAPACITOR_FILE_START + depo : basePath + paketYolu(path));
        return r;
    }

    private synchronized void oku() {
        Map<String, String> yeni = new HashMap<>();
        File f = new File(kok, "rota.json");
        if (!f.isFile()) f = new File(kok, "rota.json.yeni"); // yer değiştirme yarıda kaldıysa
        if (f.isFile()) {
            try (InputStream in = new FileInputStream(f)) {
                ByteArrayOutputStream o = new ByteArrayOutputStream();
                byte[] b = new byte[16384];
                for (int n; (n = in.read(b)) > 0; ) o.write(b, 0, n);
                JSONObject d = new JSONObject(o.toString("UTF-8")).getJSONObject("dosyalar");
                for (Iterator<String> k = d.keys(); k.hasNext(); ) {
                    String yol = k.next(), ozet = d.getString(yol);
                    if (OZET.matcher(ozet).matches()) yeni.put(yol, ozet);
                }
            } catch (IOException | org.json.JSONException e) {
                yeni.clear(); // okunamadıysa APK'nın içindeki sürüm kullanılır
            }
        }
        rota = yeni;
    }
}
