package com.soncephe.oyun;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.security.MessageDigest;
import java.util.regex.Pattern;

/**
 * Yeni uygulama paketini (APK) oyunun kendi sunucusundan indirir. Yarım kalan indirme kaldığı yerden sürer,
 * bitince boyu ve SHA-256 özeti denetlenir. Android'e bağlı değildir; bilgisayarda da denenir (deneme/ApkIndirmeDene.java).
 */
public class ApkIndirici {

    /** tur: ag (yeniden denenebilir) | disk | dosya (sunucudaki dosya beklenenle aynı değil) | iptal */
    public static class Hata extends IOException {
        public final String tur;

        Hata(String tur, String m) {
            super(m);
            this.tur = tur;
        }
    }

    private static final Pattern OZET = Pattern.compile("[0-9a-f]{64}");
    static final long EN_BUYUK = 600L * 1024 * 1024;
    private final File klasor;
    public volatile long inen;
    public volatile long toplam;
    public volatile String asama = "bos"; // bos | indir | dogrula | hazir | hata
    public volatile boolean dur;
    int denemeArasi = 1500;

    public ApkIndirici(File klasor) {
        this.klasor = klasor;
    }

    /** Yalnız HTTPS; şifresiz bağlantıya yalnız aynı cihazdaki deneme sunucusunda izin verilir. */
    static boolean adresUygun(String adres) {
        try {
            URL u = new URL(adres);
            boolean yerel = u.getHost().equals("127.0.0.1") || u.getHost().equals("localhost");
            return u.getUserInfo() == null && u.getPath().matches("(/[A-Za-z0-9_][A-Za-z0-9_.-]*)+\\.apk") && (u.getProtocol().equals("https") || (yerel && u.getProtocol().equals("http")));
        } catch (IOException e) {
            return false;
        }
    }

    public File indir(String adres, String sha, long boy) throws Hata {
        if (!adresUygun(adres) || sha == null || !OZET.matcher(sha).matches() || boy < 1 || boy > EN_BUYUK) throw new Hata("dosya", "Güncelleme bilgisi geçersiz");
        if (!klasor.isDirectory() && !klasor.mkdirs()) throw new Hata("disk", "Klasör açılamadı");
        toplam = boy;
        File hedef = new File(klasor, sha + ".apk"), yarim = new File(klasor, sha + ".yarim");
        for (File f : dosyalar()) if (!f.equals(hedef) && !f.equals(yarim)) f.delete(); // başka sürümden kalanlar
        if (hedef.length() == boy) {
            inen = boy;
            asama = "dogrula";
            if (ozet(hedef).equals(sha)) return hedef;
        }
        hedef.delete();
        if (yarim.length() > boy) yarim.delete();
        asama = "indir";
        inen = yarim.length();
        if (klasor.getUsableSpace() < boy - inen + 32L * 1024 * 1024) throw new Hata("disk", "Telefonda yer yok");
        int deneme = 0, bozuk = 0;
        while (true) {
            if (dur) throw new Hata("iptal", "Durduruldu");
            long bas = yarim.length();
            if (bas < boy) {
                Hata hata = null;
                try {
                    parca(adres, yarim, bas, boy);
                } catch (Hata e) {
                    if (!e.tur.equals("ag")) throw e;
                    hata = e;
                }
                if (yarim.length() < boy) {
                    deneme = yarim.length() > bas ? 1 : deneme + 1; // ilerleme olduysa deneme sayısı baştan
                    if (deneme >= 6) throw hata != null ? hata : new Hata("ag", "İndirme kesildi");
                    bekle((long) denemeArasi * deneme);
                    continue;
                }
            }
            asama = "dogrula";
            if (ozet(yarim).equals(sha)) {
                if (!yarim.renameTo(hedef)) throw new Hata("disk", "Dosya yerine konamadı");
                return hedef;
            }
            yarim.delete();
            inen = 0;
            asama = "indir";
            if (++bozuk > 1) throw new Hata("dosya", "İnen dosya doğrulanamadı");
        }
    }

    private void parca(String adres, File yarim, long bas, long boy) throws Hata {
        HttpURLConnection c = null;
        try {
            c = (HttpURLConnection) new URL(adres).openConnection();
            c.setInstanceFollowRedirects(false);
            c.setConnectTimeout(12000);
            c.setReadTimeout(20000);
            c.setUseCaches(false);
            c.setRequestProperty("Accept-Encoding", "identity");
            if (bas > 0) c.setRequestProperty("Range", "bytes=" + bas + "-");
            int k = c.getResponseCode();
            if (k == 416) {
                yarim.delete();
                inen = 0;
                throw new Hata("ag", "aralık geçersiz");
            }
            if (k >= 300 && k < 500 && k != 408 && k != 429) throw new Hata("dosya", "Dosya sunucuda yok (" + k + ")");
            if (k != 200 && k != 206) throw new Hata("ag", "durum " + k);
            boolean ek = k == 206;
            if (ek) {
                String a = c.getHeaderField("Content-Range");
                if (a == null || !a.startsWith("bytes " + bas + "-")) throw new Hata("ag", "yanlış aralık");
            }
            long n = ek ? bas : 0;
            inen = n;
            boolean buyuk = false;
            try (InputStream in = c.getInputStream(); FileOutputStream o = ac(yarim, ek)) {
                byte[] b = new byte[65536];
                for (int m; (m = in.read(b)) > 0; ) {
                    if (dur) throw new Hata("iptal", "Durduruldu");
                    n += m;
                    if (n > boy) {
                        buyuk = true;
                        break;
                    }
                    try {
                        o.write(b, 0, m);
                    } catch (IOException e) {
                        throw new Hata("disk", "Dosya yazılamadı");
                    }
                    inen = n;
                }
            }
            if (buyuk) {
                yarim.delete();
                inen = 0;
                throw new Hata("dosya", "Dosya beklenenden büyük");
            }
        } catch (Hata e) {
            throw e;
        } catch (IOException e) {
            throw new Hata("ag", "Bağlantı kesildi");
        } finally {
            if (c != null) c.disconnect();
        }
    }

    private static FileOutputStream ac(File f, boolean ek) throws Hata {
        try {
            return new FileOutputStream(f, ek);
        } catch (IOException e) {
            throw new Hata("disk", "Dosya açılamadı");
        }
    }

    private static void bekle(long ms) {
        try {
            Thread.sleep(ms);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }
    }

    static String ozet(File f) throws Hata {
        try (InputStream in = new FileInputStream(f)) {
            MessageDigest h = MessageDigest.getInstance("SHA-256");
            byte[] b = new byte[262144];
            for (int n; (n = in.read(b)) > 0; ) h.update(b, 0, n);
            StringBuilder s = new StringBuilder();
            for (byte x : h.digest()) s.append(Character.forDigit((x >> 4) & 15, 16)).append(Character.forDigit(x & 15, 16));
            return s.toString();
        } catch (IOException | java.security.NoSuchAlgorithmException e) {
            throw new Hata("disk", "Dosya okunamadı");
        }
    }

    private File[] dosyalar() {
        File[] l = klasor.listFiles();
        return l == null ? new File[0] : l;
    }

    /** Kurulum bittikten sonra inen paket telefonda yer tutmasın. */
    public void temizle() {
        for (File f : dosyalar()) f.delete();
    }
}
