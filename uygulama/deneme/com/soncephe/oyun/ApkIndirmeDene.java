package com.soncephe.oyun;

import java.io.*;
import java.net.*;
import java.nio.charset.StandardCharsets;
import java.nio.file.*;
import java.util.*;

/** ApkIndirici denemesi (Android gerekmez): javac -d /tmp/x ../yerel/android/ApkIndirici.java com/soncephe/oyun/ApkIndirmeDene.java && java -cp /tmp/x com.soncephe.oyun.ApkIndirmeDene [gerçek sunucudaki apk adresi, sha, boy] */
public class ApkIndirmeDene {
    static byte[] dosya;
    static long kes = -1;
    static int kod = 0, istek = 0;
    static boolean aralikYok = false;
    static final List<String> ARALIK = new ArrayList<>();
    static int ok = 0, kaldi = 0;

    static void K(String ad, boolean v, Object e) { if (v) ok++; else kaldi++; System.out.println((v ? "GEÇTİ  " : "**KALDI ") + ad + " " + e); }

    static void sunucu(ServerSocket ss) {
        while (true) try (Socket s = ss.accept()) {
            BufferedReader r = new BufferedReader(new InputStreamReader(s.getInputStream(), StandardCharsets.US_ASCII));
            String l; long bas = 0; r.readLine(); String ar = null;
            while ((l = r.readLine()) != null && !l.isEmpty()) if (l.toLowerCase().startsWith("range: bytes=")) { ar = l.substring(13); bas = Long.parseLong(ar.split("-")[0]); }
            istek++; if (ar != null) ARALIK.add(ar);
            OutputStream o = s.getOutputStream();
            if (kod != 0) { o.write(("HTTP/1.1 " + kod + " X\r\nContent-Length: 0\r\nLocation: http://127.0.0.1/x.apk\r\nConnection: close\r\n\r\n").getBytes()); continue; }
            if (aralikYok) bas = 0; boolean p = ar != null && !aralikYok;
            o.write(((p ? "HTTP/1.1 206 P\r\nContent-Range: bytes " + bas + "-" + (dosya.length - 1) + "/" + dosya.length : "HTTP/1.1 200 OK") + "\r\nContent-Length: " + (dosya.length - bas) + "\r\nConnection: close\r\n\r\n").getBytes());
            long n = dosya.length - bas; if (kes >= 0) { n = Math.min(n, kes); kes = -1; }
            o.write(dosya, (int) bas, (int) n); o.flush();
        } catch (IOException e) { if (ss.isClosed()) return; }
    }

    static String hata(ApkIndirici a, String u, String sha, long boy) { try { a.indir(u, sha, boy); return "yok"; } catch (ApkIndirici.Hata e) { return e.tur; } }

    public static void main(String[] arg) throws Exception {
        Path k = Files.createTempDirectory("sc-apk"); File d = k.resolve("apk").toFile(); dosya = new byte[3_000_000]; new Random(7).nextBytes(dosya);
        Path t = k.resolve("asil"); Files.write(t, dosya); String sha = ApkIndirici.ozet(t.toFile());
        ServerSocket ss = new ServerSocket(0, 50, InetAddress.getByName("127.0.0.1")); Thread th = new Thread(() -> sunucu(ss)); th.setDaemon(true); th.start(); String u = "http://127.0.0.1:" + ss.getLocalPort() + "/indir/SonCephe-1.apk";
        ApkIndirici a = new ApkIndirici(d); a.denemeArasi = 5;
        File f = a.indir(u, sha, dosya.length); K("tam indirme, özet doğru", ApkIndirici.ozet(f).equals(sha) && istek == 1, istek + " istek");
        a.indir(u, sha, dosya.length); K("inmiş paket yeniden inmez", istek == 1, istek);
        a.temizle(); K("temizlik", d.list().length == 0, "");
        kes = 1_200_000; a.indir(u, sha, dosya.length); K("hat kesildi: kaldığı yerden sürdü", ARALIK.size() == 1 && ARALIK.get(0).equals("1200000-"), ARALIK);
        a.temizle(); kod = 503; Files.write(new File(d, sha + ".yarim").toPath(), Arrays.copyOf(dosya, 700_000)); String h = hata(a, u, sha, dosya.length); K("sunucu kapalı: ağ hatası, yarım dosya durur", h.equals("ag") && new File(d, sha + ".yarim").length() == 700_000, h);
        kod = 0; ARALIK.clear(); a = new ApkIndirici(d); a.denemeArasi = 5; a.indir(u, sha, dosya.length); K("uygulama yeniden açılınca sürdü", ARALIK.equals(List.of("700000-")), ARALIK);
        a.temizle(); aralikYok = true; Files.write(new File(d, sha + ".yarim").toPath(), Arrays.copyOf(dosya, 500_000)); f = a.indir(u, sha, dosya.length); K("sunucu aralık bilmiyorsa baştan ve doğru", ApkIndirici.ozet(f).equals(sha), ""); aralikYok = false;
        a.temizle(); byte[] y = Arrays.copyOf(dosya, 900_000); y[5] ^= 1; Files.write(new File(d, sha + ".yarim").toPath(), y); f = a.indir(u, sha, dosya.length); K("yarım dosya bozuksa baştan iner", ApkIndirici.ozet(f).equals(sha), "");
        a.temizle(); byte[] asil = dosya; dosya = dosya.clone(); dosya[9] ^= 1; h = hata(a, u, sha, dosya.length); K("içeriği değiştirilmiş paket reddedildi", h.equals("dosya") && d.list().length == 0, h);
        dosya = Arrays.copyOf(asil, asil.length + 10); h = hata(a, u, sha, asil.length); K("beklenenden büyük paket reddedildi", h.equals("dosya") && d.list().length == 0, h); dosya = asil;
        kod = 404; h = hata(a, u, sha, dosya.length); K("404", h.equals("dosya"), h); kod = 302; h = hata(a, u, sha, dosya.length); K("yönlendirme izlenmez", h.equals("dosya"), h); kod = 0;
        int n = 0; for (String x : new String[] { "http://ornek.com/a.apk", "ftp://127.0.0.1/a.apk", "https://a:b@ornek.com/a.apk", "https://ornek.com/a.exe", "https://ornek.com/../a.apk", "file:///a.apk", "" }) if (!ApkIndirici.adresUygun(x)) n++; K("uygunsuz adresler reddedildi, HTTPS kabul", n == 7 && ApkIndirici.adresUygun("https://ornek.com/indir/SonCephe-1.apk"), n);
        a.dur = true; h = hata(a, u, sha, dosya.length); K("durdurma", h.equals("iptal"), h);
        if (arg.length == 3) { a = new ApkIndirici(d); f = a.indir(arg[0], arg[1], Long.parseLong(arg[2])); K("gerçek oyun sunucusundan gerçek APK", ApkIndirici.ozet(f).equals(arg[1]), f.length()); a.temizle(); Files.write(new File(d, arg[1] + ".yarim").toPath(), new byte[0]); }
        System.out.println("SONUÇ " + ok + " geçti, " + kaldi + " kaldı"); System.exit(kaldi > 0 ? 1 : 0);
    }
}
