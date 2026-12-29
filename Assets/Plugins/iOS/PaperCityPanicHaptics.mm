#import <UIKit/UIKit.h>

// Short taps of the phone. strength: 0 light, 1 medium, 2 strong.
extern "C" void PaperCityPanic_Tap(int strength)
{
    static UIImpactFeedbackGenerator* generators[3] = { nil, nil, nil };
    if (strength < 0 || strength > 2) return;
    if (generators[strength] == nil)
    {
        UIImpactFeedbackStyle style = strength == 0 ? UIImpactFeedbackStyleLight : strength == 1 ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleHeavy;
        generators[strength] = [[UIImpactFeedbackGenerator alloc] initWithStyle:style];
    }
    [generators[strength] impactOccurred];
    [generators[strength] prepare];
}
