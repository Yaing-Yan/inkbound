#import <UIKit/UIKit.h>

extern "C" bool InkIOSDark()
{
    if (@available(iOS 13.0, *)) {
        return [UITraitCollection currentTraitCollection].userInterfaceStyle == UIUserInterfaceStyleDark;
    }
    return false;
}
