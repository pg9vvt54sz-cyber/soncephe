package com.soncephe.oyun;

import android.security.keystore.KeyGenParameterSpec;
import android.security.keystore.KeyProperties;
import android.util.Base64;
import com.getcapacitor.JSArray;
import com.getcapacitor.JSObject;
import com.getcapacitor.Plugin;
import com.getcapacitor.PluginCall;
import com.getcapacitor.PluginMethod;
import com.getcapacitor.annotation.CapacitorPlugin;
import java.nio.charset.StandardCharsets;
import java.security.KeyPairGenerator;
import java.security.KeyStore;
import java.security.PrivateKey;
import java.security.Signature;
import java.security.cert.Certificate;
import java.security.spec.ECGenParameterSpec;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * Uygulama kanıtı: telefonun güvenli donanımında (Android Keystore) dışarı çıkarılamayan bir anahtar üretir ve sunucunun
 * tek kullanımlık sorusunu imzalar. Anahtarın belgesi (key attestation) uygulamanın paket adını ve imzasını taşır;
 * sunucu bunu Google köküne kadar doğrular (sunucu/uygkanit.js). Uygulamanın içinde hiçbir gizli bilgi yoktur.
 */
@CapacitorPlugin(name = "CihazKanit")
public class CihazKanit extends Plugin {

    private static final String AD = "sc_cihaz";
    private final ExecutorService is = Executors.newSingleThreadExecutor();

    @PluginMethod
    public void kanit(PluginCall c) {
        String soru = c.getString("soru", ""), veri = c.getString("veri", "");
        if (soru.isEmpty() || !veri.startsWith("sc1|")) {
            c.reject("istek");
            return;
        }
        is.execute(() -> {
            try {
                KeyStore ks = KeyStore.getInstance("AndroidKeyStore");
                ks.load(null);
                if (!ks.containsAlias(AD)) uret(soru);
                Signature s = Signature.getInstance("SHA256withECDSA");
                s.initSign((PrivateKey) ks.getKey(AD, null));
                s.update(veri.getBytes(StandardCharsets.UTF_8));
                JSObject r = new JSObject();
                r.put("i", b64(s.sign()));
                JSArray z = new JSArray();
                Certificate[] zincir = ks.getCertificateChain(AD);
                r.put("k", b64(zincir[0].getPublicKey().getEncoded()));
                if (zincir.length > 1) for (Certificate b : zincir) z.put(b64(b.getEncoded()));
                r.put("z", z);
                c.resolve(r);
            } catch (Exception e) {
                c.reject(e.getClass().getSimpleName() + ": " + e.getMessage());
            }
        });
    }

    private void uret(String soru) throws Exception {
        try {
            anahtar(soru.getBytes(StandardCharsets.UTF_8));
        } catch (Exception e) { // telefon belge üretemiyor: anahtar yine donanımda kalır, sunucu seviye 1 sayar
            anahtar(null);
        }
    }

    private void anahtar(byte[] soru) throws Exception {
        KeyPairGenerator g = KeyPairGenerator.getInstance(KeyProperties.KEY_ALGORITHM_EC, "AndroidKeyStore");
        KeyGenParameterSpec.Builder b = new KeyGenParameterSpec.Builder(AD, KeyProperties.PURPOSE_SIGN)
            .setAlgorithmParameterSpec(new ECGenParameterSpec("secp256r1"))
            .setDigests(KeyProperties.DIGEST_SHA256);
        if (soru != null) b.setAttestationChallenge(soru);
        g.initialize(b.build());
        g.generateKeyPair();
    }

    private static String b64(byte[] b) {
        return Base64.encodeToString(b, Base64.NO_WRAP);
    }
}
