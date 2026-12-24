// SON CEPHE: iOS ısı durumu, düşük güç modu ve kullanılabilir bellek köprüsü.
// C# tarafı: Scripts/Runtime/Performance/PlatformBridge.cs (yalnızca iOS derlemesinde çağrılır).
#import <Foundation/Foundation.h>
#include <os/proc.h>

extern "C"
{
    // 0 nominal, 1 fair, 2 serious, 3 critical
    int SC_ThermalState(void)
    {
        return (int)[[NSProcessInfo processInfo] thermalState];
    }

    int SC_LowPowerMode(void)
    {
        return [[NSProcessInfo processInfo] isLowPowerModeEnabled] ? 1 : 0;
    }

    // Uygulamanın sınırına kadar kalan bellek (bayt)
    long long SC_AvailableMemory(void)
    {
        if (@available(iOS 13.0, *)) return (long long)os_proc_available_memory();
        return 0;
    }
}
