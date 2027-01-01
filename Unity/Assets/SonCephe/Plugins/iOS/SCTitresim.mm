// SON CEPHE: iPhone dokunuş titreşimi. C# tarafı: Scripts/Runtime/Web/Hareket/Titresim.cs (yalnızca iOS derlemesinde çağrılır).
// Unity'nin ana iş parçacığı iOS'ta arayüz iş parçacığıdır; üreteçler bir kez oluşturulur, sonraki vuruş için hazır tutulur.
#import <UIKit/UIKit.h>

extern "C"
{
    // guc: 0 hafif (düğme, atış), 1 orta, 2 sert. Titreşim donanımı olmayan cihazda (iPad) sistem hiçbir şey yapmaz.
    void SCTitret(int guc)
    {
        static UIImpactFeedbackGenerator *uretec[3];
        int i = guc < 0 ? 0 : (guc > 2 ? 2 : guc);
        if (uretec[i] == nil)
        {
            UIImpactFeedbackStyle bicim = i == 0 ? UIImpactFeedbackStyleLight : (i == 1 ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleHeavy);
            uretec[i] = [[UIImpactFeedbackGenerator alloc] initWithStyle:bicim];
        }
        [uretec[i] impactOccurred];
        [uretec[i] prepare];
    }
}
