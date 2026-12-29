// Oturum anahtarı iOS Anahtar Zinciri'nde durur (CihazKasasi.cs). Yalnız bu cihazda, kilit bir kez açıldıktan sonra okunabilir; yedekle başka cihaza taşınmaz.
#import <Foundation/Foundation.h>
#import <Security/Security.h>
#include <string.h>

static NSMutableDictionary *SCKasaSorgu(const char *ad) {
    return [@{ (__bridge id)kSecClass : (__bridge id)kSecClassGenericPassword,
               (__bridge id)kSecAttrService : @"soncephe.oturum",
               (__bridge id)kSecAttrAccount : [NSString stringWithUTF8String:ad] } mutableCopy];
}

extern "C" {

int SCKasaYaz(const char *ad, const char *deger) {
    if (ad == NULL || deger == NULL) return 0;
    NSData *veri = [NSData dataWithBytes:deger length:strlen(deger)];
    NSMutableDictionary *s = SCKasaSorgu(ad);
    NSDictionary *y = @{ (__bridge id)kSecValueData : veri, (__bridge id)kSecAttrAccessible : (__bridge id)kSecAttrAccessibleAfterFirstUnlockThisDeviceOnly };
    OSStatus d = SecItemUpdate((__bridge CFDictionaryRef)s, (__bridge CFDictionaryRef)y);
    if (d == errSecItemNotFound) {
        [s addEntriesFromDictionary:y];
        d = SecItemAdd((__bridge CFDictionaryRef)s, NULL);
    }
    return d == errSecSuccess ? 1 : 0;
}

const char *SCKasaOku(const char *ad) {
    if (ad == NULL) return NULL;
    NSMutableDictionary *s = SCKasaSorgu(ad);
    s[(__bridge id)kSecReturnData] = @YES;
    s[(__bridge id)kSecMatchLimit] = (__bridge id)kSecMatchLimitOne;
    CFTypeRef v = NULL;
    if (SecItemCopyMatching((__bridge CFDictionaryRef)s, &v) != errSecSuccess || v == NULL) return NULL;
    NSData *veri = CFBridgingRelease(v);
    NSString *m = [[NSString alloc] initWithData:veri encoding:NSUTF8StringEncoding];
    return m == nil ? NULL : strdup(m.UTF8String); // Unity belleği kendisi bırakır
}

void SCKasaSil(const char *ad) {
    if (ad != NULL) SecItemDelete((__bridge CFDictionaryRef)SCKasaSorgu(ad));
}

}
