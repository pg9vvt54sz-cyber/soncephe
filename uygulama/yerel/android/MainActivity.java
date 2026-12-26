package com.soncephe.oyun;

import android.graphics.Rect;
import android.graphics.drawable.ColorDrawable;
import android.os.Build;
import android.os.Bundle;
import android.view.Display;
import android.view.MotionEvent;
import android.view.View;
import android.view.WindowManager;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.WindowInsetsControllerCompat;
import com.getcapacitor.BridgeActivity;
import java.util.Collections;

public class MainActivity extends BridgeActivity {
    @Override
    public void onCreate(Bundle savedInstanceState) {
        bridgeBuilder.setRouteProcessor(new KaynakYolu(getFilesDir())); // güncellenen dosyalar uygulama klasöründen okunur
        registerPlugin(CihazKanit.class); // uygulama oturumunun kanıtı
        registerPlugin(ApkKur.class); // uygulamanın kendisini yenileme (APK)
        super.onCreate(savedInstanceState);
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.P) { // çentikli ekranda da kenardan kenara: çentik yanında sistem şeridi kalmaz
            WindowManager.LayoutParams a = getWindow().getAttributes();
            a.layoutInDisplayCutoutMode = Build.VERSION.SDK_INT >= Build.VERSION_CODES.R ? WindowManager.LayoutParams.LAYOUT_IN_DISPLAY_CUTOUT_MODE_ALWAYS : WindowManager.LayoutParams.LAYOUT_IN_DISPLAY_CUTOUT_MODE_SHORT_EDGES;
            getWindow().setAttributes(a);
        }
        // Android 14 ve öncesi içeriği çentiğin yanından başlatır, kalan şerit beyaz görünürdü: oyun ekranın tamamını kaplar (düğmeleri çentikten oyunun kendisi uzak tutar)
        getWindow().setBackgroundDrawable(new ColorDrawable(0xFF0D0F12));
        WindowCompat.setDecorFitsSystemWindows(getWindow(), false);
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(android.R.id.content), (v, i) -> { // klavye açılınca yazı kutusu üstünde kalır
            int k = i.getInsets(WindowInsetsCompat.Type.ime()).bottom;
            v.setPadding(0, 0, 0, k);
            return k == 0 ? i : new WindowInsetsCompat.Builder(i).setInsets(WindowInsetsCompat.Type.ime(), Insets.NONE).setVisible(WindowInsetsCompat.Type.ime(), false).build();
        });
        tamEkran();
        yuksekHiz();
        // klavye kapanınca, izin penceresinden dönünce ya da telefon çubukları geri açınca yeniden gizlenir
        ViewCompat.setOnApplyWindowInsetsListener(getWindow().getDecorView(), (v, i) -> { cubukBak(i); return ViewCompat.onApplyWindowInsets(v, i); });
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

    @Override
    public void onResume() {
        super.onResume();
        tamEkran();
    }

    // Her yeni dokunuşta: çubuklar kalıcı olarak açık kalmışsa gizlenir (kısa süre görünen çubuk "açık" sayılmaz, kendi kendine kapanır)
    @Override
    public boolean dispatchTouchEvent(MotionEvent e) {
        if (e.getActionMasked() == MotionEvent.ACTION_DOWN) cubukBak(ViewCompat.getRootWindowInsets(getWindow().getDecorView()));
        return super.dispatchTouchEvent(e);
    }

    private void cubukBak(WindowInsetsCompat i) {
        if (i == null || !hasWindowFocus() || i.isVisible(WindowInsetsCompat.Type.ime())) return; // yazı yazılırken klavyeye karışılmaz
        if (i.isVisible(WindowInsetsCompat.Type.statusBars()) || i.isVisible(WindowInsetsCompat.Type.navigationBars())) getWindow().getDecorView().post(this::tamEkran);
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
