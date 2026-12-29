#import <GameKit/GameKit.h>
#import <UIKit/UIKit.h>

extern "C" UIViewController* UnityGetGLViewController();

// Closes the list of scores when the player is done with it.
@interface PaperCityPanicScoreList : NSObject <GKGameCenterControllerDelegate>
@end

@implementation PaperCityPanicScoreList
- (void)gameCenterViewControllerDidFinish:(GKGameCenterViewController*)list
{
    [list dismissViewControllerAnimated:YES completion:nil];
}
@end

static PaperCityPanicScoreList* closer = nil;

// Game Center shows its own sign-in page when it needs one. Without the capability it only answers with an error, and nothing happens.
extern "C" void PaperCityPanic_SignIn()
{
    [GKLocalPlayer localPlayer].authenticateHandler = ^(UIViewController* page, NSError* error)
    {
        if (page != nil) [UnityGetGLViewController() presentViewController:page animated:YES completion:nil];
        else if (error != nil) NSLog(@"Game Center is not available: %@", error.localizedDescription);
    };
}

extern "C" bool PaperCityPanic_IsSignedIn()
{
    return [GKLocalPlayer localPlayer].isAuthenticated;
}

// Game Center keeps the best score of every player, so sending the same one again does no harm.
extern "C" void PaperCityPanic_SendScore(const char* board, int score)
{
    if (![GKLocalPlayer localPlayer].isAuthenticated) return;
    [GKLeaderboard submitScore:score context:0 player:[GKLocalPlayer localPlayer] leaderboardIDs:@[ [NSString stringWithUTF8String:board] ]
             completionHandler:^(NSError* error)
    {
        if (error != nil) NSLog(@"The score was not sent: %@", error.localizedDescription);
    }];
}

extern "C" void PaperCityPanic_ShowScores(const char* board)
{
    if (![GKLocalPlayer localPlayer].isAuthenticated) return;
    if (closer == nil) closer = [[PaperCityPanicScoreList alloc] init];
    GKGameCenterViewController* list = [[GKGameCenterViewController alloc] initWithLeaderboardID:[NSString stringWithUTF8String:board]
                                                                                     playerScope:GKLeaderboardPlayerScopeGlobal
                                                                                       timeScope:GKLeaderboardTimeScopeAllTime];
    list.gameCenterDelegate = closer;
    [UnityGetGLViewController() presentViewController:list animated:YES completion:nil];
}
