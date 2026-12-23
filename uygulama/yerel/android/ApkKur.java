package com.soncephe.oyun;

import android.content.ActivityNotFoundException;
import android.content.Intent;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.content.pm.Signature;
import android.net.Uri;
import android.os.Build;
import android.provider.Settings;
import androidx.core.content.FileProvider;
import com.getcapacitor.JSObject;
import com.getcapacitor.Plugin;
import com.getcapacitor.PluginCall;
import com.getcapacitor.PluginMethod;
import com.getcapacitor.annotation.CapacitorPlugin;
import java.io.File;
import java.util.Arrays;
import java.util.HashSet;
import java.util.Set;

/**
 * Uygulamanın kendisini (kabuk) yeniler: yeni APK'yı indirir, doğrular ve Android'in kurulum ekranını açar.
 * Android sessiz kuruluma izin vermez: son adımda "Kur"a (Güncelle) oyuncu basar. Başka paket, eski sürüm ya da başka
 * anahtarla imzalanmış dosya kurulum ekranına hiç gönderilmez (aynı denetimi Android de yapar).
 */
@CapacitorPlugin(name = "ApkKur")
public class ApkKur extends Plugin {

    private ApkIndirici ind;
    private Thread is;
    private volatile File hazir;
    private volatile String hataTur = "", hataYazi = "", istenen = "", asama = "bos";

    @Override
    public void load() {
        ind = new ApkIndirici(new File(getContext().getFilesDir(), "apk"));
    }

    @SuppressWarnings("deprecation")
    private static int imzaBayragi() {
        return Build.VERSION.SDK_INT >= 28 ? PackageManager.GET_SIGNING_CERTIFICATES : PackageManager.GET_SIGNATURES;
    }

    @SuppressWarnings("deprecation")
    private static long kod(PackageInfo p) {
        return Build.VERSION.SDK_INT >= 28 ? p.getLongVersionCode() : p.versionCode;
    }

    @SuppressWarnings("deprecation")
    private static Set<Signature> imzalar(PackageInfo p) {
        Signature[] l = Build.VERSION.SDK_INT >= 28 ? (p.signingInfo == null ? null : p.signingInfo.getApkContentsSigners()) : p.signatures;
        return l == null ? new HashSet<>() : new HashSet<>(Arrays.asList(l));
    }

    private PackageInfo kurulu() throws PackageManager.NameNotFoundException {
        return getContext().getPackageManager().getPackageInfo(getContext().getPackageName(), imzaBayragi());
    }

    private boolean izinVar() {
        return Build.VERSION.SDK_INT < 26 || getContext().getPackageManager().canRequestPackageInstalls();
    }

    @PluginMethod
    public void bilgi(PluginCall call) {
        try {
            PackageInfo p = kurulu();
            JSObject o = new JSObject();
            o.put("kod", kod(p));
            o.put("ad", p.versionName);
            o.put("paket", p.packageName);
            o.put("izin", izinVar());
            call.resolve(o);
        } catch (Exception e) {
            call.reject("bilgi okunamadı");
        }
    }

    /** { url, sha, boy }: indirme arka planda sürer, durum() ile izlenir. */
    @PluginMethod
    public synchronized void indir(PluginCall call) {
        final String url = call.getString("url", ""), sha = call.getString("sha", "");
        final long boy = call.getData().optLong("boy", 0);
        if (is != null && is.isAlive()) {
            if (sha.equals(istenen)) call.resolve();
            else call.reject("başka indirme sürüyor");
            return;
        }
        istenen = sha;
        hazir = null;
        hataTur = "";
        hataYazi = "";
        asama = "";
        ind.inen = 0;
        ind.toplam = boy;
        ind.asama = "indir";
        ind.dur = false;
        is = new Thread(() -> {
            try {
                File f = ind.indir(url, sha, boy);
                denetle(f);
                hazir = f;
                asama = "hazir";
            } catch (ApkIndirici.Hata e) {
                hataTur = e.tur;
                hataYazi = e.getMessage();
                asama = "hata";
            } catch (RuntimeException e) {
                hataTur = "dosya";
                hataYazi = "Paket okunamadı";
                asama = "hata";
            }
        }, "sc-apk");
        is.start();
        call.resolve();
    }

    private void denetle(File f) throws ApkIndirici.Hata {
        PackageInfo y = getContext().getPackageManager().getPackageArchiveInfo(f.getAbsolutePath(), imzaBayragi()), k;
        try {
            k = kurulu();
        } catch (PackageManager.NameNotFoundException e) {
            throw new ApkIndirici.Hata("dosya", "Kurulu sürüm okunamadı");
        }
        String tur, m;
        if (y == null || !k.packageName.equals(y.packageName)) {
            tur = "dosya";
            m = "Paket bu oyuna ait değil";
        } else if (kod(y) <= kod(k)) {
            tur = "surum";
            m = "Paket daha yeni değil";
        } else if (!imzalar(y).isEmpty() && !imzalar(y).equals(imzalar(k))) {
            tur = "imza";
            m = "Paket başka anahtarla imzalı";
        } else return;
        f.delete();
        throw new ApkIndirici.Hata(tur, m);
    }

    @PluginMethod
    public void durum(PluginCall call) {
        JSObject o = new JSObject();
        o.put("asama", asama.isEmpty() ? ind.asama : asama);
        o.put("inen", ind.inen);
        o.put("toplam", ind.toplam);
        o.put("tur", hataTur);
        o.put("yazi", hataYazi);
        o.put("izin", izinVar());
        call.resolve(o);
    }

    /** "Bu kaynaktan izin ver" ekranı (Android 8 ve üstü, yalnız bir kez gerekir). */
    @PluginMethod
    public void izinAc(PluginCall call) {
        if (Build.VERSION.SDK_INT >= 26) {
            try {
                getActivity().startActivity(new Intent(Settings.ACTION_MANAGE_UNKNOWN_APP_SOURCES, Uri.parse("package:" + getContext().getPackageName())));
            } catch (ActivityNotFoundException e) {
                call.reject("ayar ekranı açılamadı");
                return;
            }
        }
        call.resolve();
    }

    @PluginMethod
    public void kur(PluginCall call) {
        File f = hazir;
        if (f == null || !f.isFile()) {
            call.reject("paket hazır değil");
            return;
        }
        if (!izinVar()) {
            call.reject("izin yok");
            return;
        }
        Uri u = FileProvider.getUriForFile(getContext(), getContext().getPackageName() + ".fileprovider", f);
        Intent i = new Intent(Intent.ACTION_VIEW);
        i.setDataAndType(u, "application/vnd.android.package-archive");
        i.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION | Intent.FLAG_ACTIVITY_NEW_TASK);
        try {
            getActivity().startActivity(i);
            call.resolve();
        } catch (ActivityNotFoundException e) {
            call.reject("kurulum ekranı açılamadı");
        }
    }

    /** Uygulama güncel: inen paket silinir. */
    @PluginMethod
    public synchronized void temizle(PluginCall call) {
        if (is == null || !is.isAlive()) ind.temizle();
        call.resolve();
    }

    @Override
    protected void handleOnDestroy() {
        ind.dur = true; // yarım dosya saklanır, sonraki açılışta sürer
    }
}
