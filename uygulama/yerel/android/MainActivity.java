package com.soncephe.oyun;

import android.os.Bundle;
import com.getcapacitor.BridgeActivity;

public class MainActivity extends BridgeActivity {
    @Override
    public void onCreate(Bundle savedInstanceState) {
        bridgeBuilder.setRouteProcessor(new KaynakYolu(getFilesDir())); // güncellenen dosyalar uygulama klasöründen okunur
        registerPlugin(ApkKur.class); // uygulamanın kendisini yenileme (APK)
        super.onCreate(savedInstanceState);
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
