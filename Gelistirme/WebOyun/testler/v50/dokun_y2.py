f='/home/user/SonCephe_VPS/uygulama/yerel/android/MainActivity.java'; s=open(f,encoding='utf8').read()
L=[("import android.view.Display;\nimport android.view.View;","import android.view.Display;\nimport android.view.MotionEvent;\nimport android.view.View;"),
("import androidx.core.view.WindowCompat;","import androidx.core.view.ViewCompat;\nimport androidx.core.view.WindowCompat;"),
("        super.onCreate(savedInstanceState);\n        tamEkran();\n        yuksekHiz();\n","""        super.onCreate(savedInstanceState);
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.P) { // çentikli ekranda da kenardan kenara: çentik yanında sistem şeridi kalmaz
            WindowManager.LayoutParams a = getWindow().getAttributes();
            a.layoutInDisplayCutoutMode = Build.VERSION.SDK_INT >= Build.VERSION_CODES.R ? WindowManager.LayoutParams.LAYOUT_IN_DISPLAY_CUTOUT_MODE_ALWAYS : WindowManager.LayoutParams.LAYOUT_IN_DISPLAY_CUTOUT_MODE_SHORT_EDGES;
            getWindow().setAttributes(a);
        }
        tamEkran();
        yuksekHiz();
        // klavye kapanınca, izin penceresinden dönünce ya da telefon çubukları geri açınca yeniden gizlenir
        ViewCompat.setOnApplyWindowInsetsListener(getWindow().getDecorView(), (v, i) -> { cubukBak(i); return ViewCompat.onApplyWindowInsets(v, i); });
"""),
("    // Oyunda parmak kenardan kayınca","""    @Override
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

    // Oyunda parmak kenardan kayınca""")]
for a,b in L: assert s.count(a)==1,a; s=s.replace(a,b)
open(f,'w',encoding='utf8').write(s)
f='/home/user/SonCephe_VPS/uygulama/yerel/ios/KaynakYolu.swift'; s=open(f,encoding='utf8').read()
a="""    override var preferredScreenEdgesDeferringSystemGestures: UIRectEdge {
        return .all
    }
"""
b=a+"""
    // false kalmalı: true olursa iOS yukarıdaki korumayı alt kenarda yok sayar, ana ekran çizgisi tek kaydırışta çalışır
    override var prefersHomeIndicatorAutoHidden: Bool {
        return false
    }

    override var prefersStatusBarHidden: Bool {
        return true
    }

    override func viewDidAppear(_ animated: Bool) {
        super.viewDidAppear(animated)
        kenarKoru()
        NotificationCenter.default.addObserver(self, selector: #selector(kenarKoru), name: UIApplication.didBecomeActiveNotification, object: nil)
        NotificationCenter.default.addObserver(self, selector: #selector(kenarKoru), name: UIResponder.keyboardDidHideNotification, object: nil)
    }

    override func viewDidDisappear(_ animated: Bool) {
        super.viewDidDisappear(animated)
        NotificationCenter.default.removeObserver(self, name: UIApplication.didBecomeActiveNotification, object: nil)
        NotificationCenter.default.removeObserver(self, name: UIResponder.keyboardDidHideNotification, object: nil)
    }

    // iOS kenar korumasını uygulamaya dönünce ve klavye kapanınca unutabiliyor: yeniden sorması istenir
    @objc private func kenarKoru() {
        setNeedsUpdateOfScreenEdgesDeferringSystemGestures()
        setNeedsUpdateOfHomeIndicatorAutoHidden()
        setNeedsStatusBarAppearanceUpdate()
    }
"""
assert s.count(a)==1; open(f,'w',encoding='utf8').write(s.replace(a,b))
f='/tmp/claude-0/s/063057783081/scratchpad/v50/t/dokun49.cjs'; s=open(f).read()
a="await W(2500);\n    const orta"; assert s.count(a)==1
s=s.replace(a,"await W(1500); await p.evaluate(() => { const R = __scL.renderer; R.render = () => {}; }); /* çizim kapalı: yalnız dokunma ölçülür */ await W(400);\n    const orta"); open(f,'w').write(s)
