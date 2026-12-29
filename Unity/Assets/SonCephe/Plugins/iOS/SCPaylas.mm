// Telefonun paylaşma penceresi (Paylasim.cs): yalnız oyuncunun çektiği görüntü ya da paylaşmak istediği hata kaydı (.txt) verilir. Fotoğraf arşivi izni istenmesin diye "Resmi Kaydet" gösterilmez (Info.plist'te izin açıklaması yoktur).
#import <UIKit/UIKit.h>

extern UIViewController *UnityGetGLViewController();

extern "C" {

int SCPaylasResim(const char *yol) {
    if (yol == NULL) return 0;
    NSURL *u = [NSURL fileURLWithPath:[NSString stringWithUTF8String:yol]];
    if (![[NSFileManager defaultManager] fileExistsAtPath:u.path]) return 0;
    UIViewController *v = UnityGetGLViewController();
    if (v == nil || v.presentedViewController != nil) return 0;
    UIActivityViewController *a = [[UIActivityViewController alloc] initWithActivityItems:@[ u ] applicationActivities:nil];
    a.excludedActivityTypes = @[ UIActivityTypeSaveToCameraRoll, UIActivityTypeAssignToContact ];
    UIPopoverPresentationController *p = a.popoverPresentationController;   // iPad: baloncuk bir yere bağlanmalı
    if (p != nil) { p.sourceView = v.view; p.sourceRect = CGRectMake(CGRectGetMidX(v.view.bounds), CGRectGetMidY(v.view.bounds), 1, 1); p.permittedArrowDirections = 0; }
    [v presentViewController:a animated:YES completion:nil];
    return 1;
}

}
