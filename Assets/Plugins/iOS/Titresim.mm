#import <UIKit/UIKit.h>
// Kisa ve yumusak dokunsal geri bildirim (0 hafif, 1 orta, 2 guclu)
static UIImpactFeedbackGenerator *alUretici[3];
extern "C" void _AlTitre(int guc)
{
    if (guc < 0) guc = 0; if (guc > 2) guc = 2;
    dispatch_async(dispatch_get_main_queue(), ^{
        if (alUretici[guc] == nil)
        {
            UIImpactFeedbackStyle s = guc == 0 ? UIImpactFeedbackStyleLight : (guc == 1 ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleHeavy);
            alUretici[guc] = [[UIImpactFeedbackGenerator alloc] initWithStyle:s];
        }
        [alUretici[guc] impactOccurred]; [alUretici[guc] prepare];
    });
}
