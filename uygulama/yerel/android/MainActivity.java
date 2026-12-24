package com.soncephe.oyun;

import android.graphics.Rect;
import android.os.Build;
import android.os.Bundle;
import android.view.Display;
import android.view.View;
import android.view.WindowManager;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.WindowInsetsControllerCompat;
import com.getcapacitor.BridgeActivity;
import java.util.Collections;

public class MainActivity extends BridgeActivity {
    @Override
    public void onCreate(Bundle savedInstanceState) {
        bridgeBuilder.setRouteProcessor(new KaynakYolu(getFilesDir())); // güncellenen dosyalar uygulama klasöründen okunur
        registerPlugin(ApkKur.class); // uygulamanın kendisini yenileme (APK)
        super.onCreate(savedInstanceState);
        tamEkran();
        yuksekHiz();
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) { // kenardan başlayan parmak "geri" sayılmasın
            View kok = getWindow().getDecorView();
            kok.addOnLayoutChangeListener((v, l, t, r, b, el, et, er, eb) -> v.setSystemGestureExclusionRects(Collections.singletonList(new Rect(0, 0, r - l, b - t))));
        }
    }

    @Override
    public void onWindowFocusChanged(boolean odakta) {
        super.onWindowFocusChanged(odakta);
        if (odakta) { tamEkran(); yuksekHiz(); }
    }

    // Oyunda parmak kenardan kayınca bildirim perdesi inmesin: çubuklar gizli kalır, ilk kaydırışta yalnız kısa süre görünüp kaybolur
    private void tamEkran() {
        WindowInsetsControllerCompat c = WindowCompat.getInsetsController(getWindow(), getWindow().getDecorView());
        c.setSystemBarsBehavior(WindowInsetsControllerCompat.BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE);
        c.hide(WindowInsetsCompat.Type.systemBars());
    }

    // Ekran 90/120 Hz destekliyorsa oyun bu hızda çizilir (çoğu telefon uygulamaları 60'ta açar). Çözünürlük değişmez; 120'nin üstü istenmez
    private void yuksekHiz() {
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.M) return;
        Display d = getWindowManager().getDefaultDisplay();
        Display.Mode simdi = d.getMode(), en = simdi;
        for (Display.Mode m : d.getSupportedModes()) {
            if (m.getPhysicalWidth() != simdi.getPhysicalWidth() || m.getPhysicalHeight() != simdi.getPhysicalHeight() || m.getRefreshRate() > 121f) continue;
            if (en.getRefreshRate() > 121f || m.getRefreshRate() > en.getRefreshRate()) en = m;
        }
        WindowManager.LayoutParams a = getWindow().getAttributes();
        if (a.preferredDisplayModeId == en.getModeId()) return;
        a.preferredDisplayModeId = en.getModeId();
        getWindow().setAttributes(a);
    }

    // Telefon belleği azalınca oyuna haber verilir; oyun kullanmadığı model ve dokuları bırakır
    @Override
    public void onTrimMemory(int seviye) {
        super.onTrimMemory(seviye);
        if (seviye >= TRIM_MEMORY_RUNNING_LOW && seviye != TRIM_MEMORY_UI_HIDDEN) bellekAz(); // arka plana geçmek tek başına uyarı değildir
    }

    @Override
    public void onLowMemory() {
        super.onLowMemory();
        bellekAz();
    }

    private void bellekAz() {
        if (getBridge() == null || getBridge().getWebView() == null) return;
        getBridge().getWebView().post(() -> getBridge().getWebView().evaluateJavascript("window.dispatchEvent(new Event('scBellekAz'))", null));
    }
}
