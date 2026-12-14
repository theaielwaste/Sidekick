#import <AppKit/AppKit.h>

int SidekickFocus(void) {
    @autoreleasepool {
        NSRunningApplication *app = NSWorkspace.sharedWorkspace.frontmostApplication;
        if (app.processIdentifier == getpid()) return 1;
        for (NSString *name in @[app.localizedName ?: @"", app.executableURL.lastPathComponent ?: @""]) {
            NSString *key = [name.lowercaseString stringByReplacingOccurrencesOfString:@" " withString:@""];
            if ([@[@"pathofexile", @"pathofexile2", @"pathofexile.exe", @"pathofexile_x64.exe",
                   @"pathofexilesteam.exe", @"pathofexilesteam_x64.exe", @"pathofexile2.exe",
                   @"pathofexile2steam.exe"] containsObject:key]) return 2;
        }
        return 0;
    }
}
