// SON CEPHE – iPhone kenar koruması (KaynakYolu.swift › OyunGorunumu ile aynı iş), Mac gerektirmeden derlenir: kenar_ekle.py
// Eski (31.0) kabuktaki OyunGorunumu sınıfına çalışırken eklenir: üst/alt kenardan tek kaydırış oyuna kalır, sistem önce yalnız küçük bir tutamaç gösterir.
// Sınıf yoksa ya da yöntem zaten varsa (yeni Mac kabuğu) hiçbir şey yapmaz.
typedef struct objc_class *Class; typedef struct objc_object *id; typedef struct objc_selector *SEL; typedef void (*IMP)(void); typedef unsigned long NSUInteger;
struct objc_super { id receiver; Class super_class; };
extern Class objc_getClass(const char *); extern Class class_getSuperclass(Class); extern SEL sel_registerName(const char *);
extern _Bool class_addMethod(Class, SEL, IMP, const char *); extern _Bool class_respondsToSelector(Class, SEL);
extern void objc_msgSend(void); extern void objc_msgSendSuper(void);
extern id UIApplicationDidBecomeActiveNotification, UIKeyboardDidHideNotification;
static Class sinif;

static void iste(id s, const char *ad) { SEL q = sel_registerName(ad); if (class_respondsToSelector(sinif, q)) ((void (*)(id, SEL))objc_msgSend)(s, q); }
static NSUInteger kenarlar(id s, SEL c) { return 15; /* UIRectEdgeAll */ }
static _Bool cizgiGizli(id s, SEL c) { return 0; }
static void koru(id s, SEL c) { iste(s, "setNeedsUpdateOfScreenEdgesDeferringSystemGestures"); iste(s, "setNeedsUpdateOfHomeIndicatorAutoHidden"); }
static id merkez(void) { return ((id (*)(id, SEL))objc_msgSend)((id)objc_getClass("NSNotificationCenter"), sel_registerName("defaultCenter")); }
static void ust(id s, SEL c, _Bool a) { struct objc_super u = { s, class_getSuperclass(sinif) }; ((void (*)(struct objc_super *, SEL, _Bool))objc_msgSendSuper)(&u, c, a); }
static void gorundu(id s, SEL c, _Bool a) {
  ust(s, c, a); koru(s, c); id m = merkez(); SEL ek = sel_registerName("addObserver:selector:name:object:"), k = sel_registerName("scKenarKoru"); id L[2] = { UIApplicationDidBecomeActiveNotification, UIKeyboardDidHideNotification };
  for (int i = 0; i < 2; i++) ((void (*)(id, SEL, id, SEL, id, id))objc_msgSend)(m, ek, s, k, L[i], 0);
}
static void kayboldu(id s, SEL c, _Bool a) {
  ust(s, c, a); id L[2] = { UIApplicationDidBecomeActiveNotification, UIKeyboardDidHideNotification };
  for (int i = 0; i < 2; i++) ((void (*)(id, SEL, id, id, id))objc_msgSend)(merkez(), sel_registerName("removeObserver:name:object:"), s, L[i], 0);
}
__attribute__((constructor)) static void basla(void) {
  sinif = objc_getClass("_TtC3App12OyunGorunumu"); if (!sinif) return;
  // önce bu yöntem: zaten kendi tanımı varsa class_addMethod olumsuz döner ve öbürlerine dokunulmaz
  if (!class_addMethod(sinif, sel_registerName("preferredScreenEdgesDeferringSystemGestures"), (IMP)kenarlar, "Q16@0:8")) return;
  class_addMethod(sinif, sel_registerName("prefersHomeIndicatorAutoHidden"), (IMP)cizgiGizli, "B16@0:8");
  class_addMethod(sinif, sel_registerName("scKenarKoru"), (IMP)koru, "v16@0:8");
  if (class_addMethod(sinif, sel_registerName("viewDidAppear:"), (IMP)gorundu, "v20@0:8B16")) class_addMethod(sinif, sel_registerName("viewDidDisappear:"), (IMP)kayboldu, "v20@0:8B16");
}
