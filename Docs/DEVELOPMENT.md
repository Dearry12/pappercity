# Development guide

How to run, build and change Paper City Panic, with every rule and number in the game. For a short introduction, see the [README](../README.md).
The project folder is still called `KotaKertas`.

## Run it

1. Open the project in Unity 6000.7.1f1, then open `Assets/Scenes/Prototype.unity`.
2. In the Game window, pick a portrait ratio such as 9:19.5. Press Play, and start from the menu.
3. To start over, open **Settings** in the menu and choose **Start over**. This also deletes your stars, cards, scraps and crafted things.

## Try it on an iPhone

1. In Unity Hub, open **Installs**, then **Manage** and **Add modules** for 6000.7.1f1, and add **iOS Build Support**. Restart Unity.
2. In Unity, choose **Paper City Panic > Build for iPhone**. It makes an Xcode project in `Builds/iOS`, sets the app icon, and compresses the pictures for the phone.
3. Open `Unity-iPhone.xcodeproj` in Xcode. Under **Signing & Capabilities**, pick your team for the target **Unity-iPhone**. Later builds remember it.
4. Connect the iPhone, turn on **Developer Mode** on it (Settings > Privacy & Security), choose it at the top of Xcode, and press Run.

## How to play

- **Hold:** the magnet's circle grows, and the metal inside it sticks to both poles. A quick tap only reaches a little.
- **Let go:** the metal flies out by itself, outermost first. A thin hostile gets one piece. A thick one gets a **ball** of several pieces.
- **Ball:** also hurts other hostiles around the hit by 1. Without enough metal it only wounds.
- **LET GO!** in big green letters, a lifting hand and a green circle show the moment to throw. For a new player, time slows down until the first three throws. After that the sign only comes when a player holds on for a long time.
- **Ammo dots** above the magnet count the metal it holds. The last one is red.
- **Empty magnet:** the magnet turns grey, "EMPTY!" and a sound tell you, the city goes darker, and green dots flow to the nearest ammo. Loose ammo has a white edge and a warm glow.
- **The outer circle is power:** every sting makes it smaller and knocks off two pieces. None left means a 3 second stun. One comes back after 7 seconds without a sting.
- **Ammo lives in the city:** used ammo bounces away and lands on the roofs, so you have to go and get it.
- **Swing throw:** a long, fast move fills the bar under the magnet. Let go right after it, and all metal hits twice as hard and reaches a little further. Shaking on one spot fills nothing.
- **Magnet pulse:** the button at the bottom right. Full after 12 sleeping hostiles. Pushes every hostile up and calls all the ammo.
- **Super mode:** 10 sleepers in one combo turn the pulse button into a star (20 in Endless Panic). Tap it for 6 seconds of Super: nothing can sting the magnet, and every hostile its ring touches flies off asleep. A boss only loses about a quarter of its hit points. The star next to the combo shows how far you are. Once it is full, it waits for you.
- **Paper people** float down on paper parachutes. Catch them with the circle, at most two at a time, and fly close to the roofs. They hop off by themselves: 50 points and 3% city repair each. A sting shakes them off, and a missed one lands softly, without a penalty.
- **Mystery gifts** hang from a parachute for a while. Hold one in the circle for 3 seconds to open it, with hostiles all around. What is inside is always good: magic ammo, 15% city repair, a full pulse or 15 paper scraps. A gift you leave floats away, without a penalty.
- **Magic ammo** has a golden ring, works once, and leaves after 10 seconds.
- **The cat bar** at the top is the time left, shown as the cat's energy. Red stripes mark the panic, and a crown marks the boss.

| Magic ammo | What it does |
|---|---|
| Battery | Zaps up to 4 more hostiles |
| Spring | Jumps on to up to 5 more hostiles |
| Bell | Everything around the hit falls slower for 4 seconds |

| Aim mark | Meaning |
|---|---|
| Yellow ring | One piece is enough |
| Large orange ring | Will get a ball |
| Large white ring | All the metal goes, but it only wounds |
| Small pale ring | Hold a little longer, or there is not enough metal |
| Red ring | The magnet is empty, stay away |

## Finding your way

Everything outside a level is one scrapbook. The bar at the bottom is on every page, and a red dot means there is something to do there.

| Place | How to get there | What is on it |
|---|---|---|
| Home | The big round button in the middle | Play, Endless Panic, Missions, Album, Help, Settings |
| Upgrade | Left on the bar | Magnet power and Magnet Cards |
| Town | Next to Upgrade on the bar | The People town |
| Craft | Next to Home on the bar | Recipes for the town. **City and magnet** has the decorations, costumes and trophies |
| Shop | Far right on the bar | Three new things a day, trading, rare residents |
| Map | **Play** on Home | All worlds and levels. Drag to scroll |
| Missions | The clipboard on Home, after the first win | Daily missions, the stamp card, gems and materials |
| Album | The blue book on Home, after the first sleeping tool | Every tool that fell asleep, with a safety tip and prizes |

- Tap a level on the map to see its stars, then **Start**, or **Upgrade** first. From there, **Map** leads back.
- **Settings > Big moves** switches off turning pages, shaking and spinning rays, for players who do not like them.
- **Settings > New player** lends the game to a friend. It starts with the tutorial and its own empty progress, and **Back to my game** brings yours back. Nothing of the friend is kept or sent to the leaderboard.
- **Settings > Vibration** switches off the short taps of the iPhone.

## Languages

The game is in English and Indonesian. The first time, it takes the language of the phone. The yellow button in **Settings** changes it.

All translations are in `Assets/Text/Indonesian.txt`, one line for each text: `Win # levels = Menangkan # level`. `#` stands for any number. The code only writes English, and `PaperUi.Label` looks up the translation. After you add or change an English text, change its line in that file too. A text without a line stays English.

## Tutorial

A new player starts in the tutorial, before the menu. Each lesson shows a moving picture first, and then the player does it. Nothing can be lost.

| Step | What the player learns | Done when |
|---|---|---|
| Welcome | Angry eyes mean danger, no eyes mean ammo | Tap |
| Pick up metal | Hold and drag over the roofs | 3 pieces picked up |
| Let go to shoot | Get close, then lift the finger | A hanging pushpin is asleep |
| Tough ones | Paper bands need 3 pieces at once | Hanging scissors are asleep |
| Save the city! | Hostiles must not land | 3 slow pushpins are asleep |
| Cat bar and city bar | How to win and how to lose | Tap |
| Ready | 30 paper scraps, only once | Tap |

- A paper hand shows the move until the player does it, and comes back after 4 idle seconds.
- **Skip** leaves at any time. To play it again, open **Help** in the menu.
- Later things get one short tip, the first time they happen in a level: a sting, a full pulse, the panic, the first swing throw, the first full combo, the first paper person and every kind of magic ammo. Only one tip shows at a time.

### Demos

Every new feature comes with a demo. The first time it shows up, the game stops and a **NEW!** card opens with a moving picture and two short lines. After **Try it!** hostiles fall slower for 9 seconds, and nothing hurts the city. To watch a demo again, open **Help** in the menu and choose **Watch the demos**.

There are 14: the album, the five city surprises, the box of pushpins, the twin scissors, the mystery gift, the boss, the weak spot, the garden claw, the pruning shears, and the plant tag.

## Worlds

Each world is another box, with five levels. The fifth is the boss.

| World | Easy | Medium | Hard | Boss | New ammo |
|---|---|---|---|---|---|
| Shoebox City | Pushpin | Compass | Scissors, Ruler | Giant Scissors | Paper clip, Coin |
| Pizza Box Town | Toothpick | Fork | Grater | Pizza Cutter | Bottle cap |
| Sewing Box Village | Needle | Safety Pin | Seam Ripper | Pincushion King | Bobbin |
| Moving Box Harbor | Nail | Screw | Box Cutter | The Old Saw | Nut |
| Garden Crate | Thorny rose | Trowel, Garden claw | Pruning shears | The Old Rake | Plant tag |

Tough hostiles wear **paper bands**. They tear off one by one, so you can see how much a hostile can still take. Bosses have a bar in three colors instead.

| Hostile | Hit points | Bands | What it does |
|---|---|---|---|
| Pushpin | 1 | 0 | Falls fast |
| Compass | 2 | 1 | Walks sideways, rests, walks back |
| Scissors | 3 | 2 | Slow, knocks metal off the magnet |
| Ruler | 4 | 3 | Takes double damage at its ends |
| Giant Scissors | 28 | 0 | Boss. Knocks metal off the magnet |
| Toothpick | 3 | 0 | Falls very fast |
| Fork | 7 | 2 | Lines up with the magnet, shakes, then dives |
| Grater | 12 | 2 | Wide, knocks metal off the magnet |
| Pizza Cutter | 125 | 0 | Boss. Rolls from wall to wall |
| Needle | 8 | 1 | Falls fast with a small swing |
| Safety Pin | 17 | 2 | Glides from wall to wall |
| Box of pushpins | 10 | 1 | Bursts open into 3 pushpins. A ball, a swing throw or Super mode puts them to sleep with it |
| Seam Ripper | 24 | 3 | Walks in quick steps, knocks metal off the magnet |
| Twin scissors | 14 each | 2 | Tied with a ribbon. One alone only dozes, and wakes up after 4 seconds with half its hit points |
| Pincushion King | 280 | 0 | Boss. Drops needles while it sways |
| Nail | 9 | 1 | Heavy and very fast |
| Screw | 23 | 2 | Twists in wide swings |
| Box Cutter | 31 | 3 | Lines up, dives, and knocks metal off the magnet |
| The Old Saw | 380 | 0 | Boss. Very wide, drops nails |
| Thorny rose | 14 | 1 | Floats down in wide swings |
| Trowel | 32 | 2 | Lines up, then dives |
| Garden claw | 36 | 2 | Steals one piece of metal, once. The piece stops the next hit, and comes back when the claw sleeps |
| Pruning shears | 52 | 3 | Open and close. Closed they take half, open they take double. Knock metal off the magnet |
| The Old Rake | 580 | 0 | Boss. Very wide, sweeps the metal off the roofs |

The box of pushpins comes down late in 2-4 and 4-3, and from the third level of Shoebox City on Hard and Very Hard. The twins come late in 3-4 and 4-4. Both also come in Endless Panic.

**The cat is clever:** when the magnet stays in one place for 2 seconds, the next item drops far away from it.

### Boss fights

- A boss comes down slowly, in about 30 seconds. When it lands, it cuts 20% off the city and jumps up again, with the hit points it had. A boss level is only won when the boss sleeps.
- Every fight has three parts, one for each color of the bar. At every new part the boss is thrown back up a little.
- When the star glows, its **weak spot** is open: all metal hits twice as hard. Aiming goes there by itself.

| Boss | Part 1 | Part 2 | Part 3 |
|---|---|---|---|
| Giant Scissors | Comes down | Opens now and then: weak | Lines up, dives, gets stuck: weak |
| Pizza Cutter | Rolls | Rolls faster and hops | Rolls, then gets dizzy: weak |
| Pincushion King | Drops needles | A ring of needles halves every hit, then it is gone: weak | Sways, then rests: weak |
| The Old Saw | Drops nails | Saws from wall to wall | Saws, then gets stuck: weak |
| The Old Rake | Sways | Sweeps: loose metal slides to one side, and back again | Sweeps, then its own handle knocks it over: weak |

### City surprises

Once in the third and the fourth level of every world, something happens to the whole city for 6 seconds. A sign warns 1.5 seconds before. It never meets the panic. In Endless Panic it can come from the fourth wave on.

| World | Surprise | What it does |
|---|---|---|
| Shoebox City | A fan | Hostiles drift to one side |
| Pizza Box Town | Warm steam | Hostiles fall half as fast |
| Sewing Box Village | Metal buttons | 6 extra pieces of ammo with power 2. Each works once |
| Moving Box Harbor | The box tips over | Loose metal slides to one side, and hostiles drift a little. The picture only leans with **Big moves** on |
| Garden Crate | Sunflowers | They grow over the city, and throw every hostile back up once. A boss is too heavy |

| Ammo | Power | Weight |
|---|---|---|
| Paper clip | 1 | 0.5 |
| Bottle cap | 2 | 0.9 |
| Bobbin | 2 | 1.0 |
| Coin | 3 | 1.5 |
| Nut | 3 | 1.2 |
| Plant tag | 3 | 0.6 |

## Rewards

- **Stars:** one for finishing a level, one for keeping the city at 80% or more, and one for never getting stunned.
- **Paper scraps:** one for every sleeping hostile, plus five for each star. Spend them on upgrades or at the Craft Table.
- **Magnet Cards:** pick one of three after the first win on a level.
- **Materials:** cardboard, foil, buttons, tape and wood, one kind per world. They are spent at the Craft Table and on wishes in the town.
- **Origami gems:** from daily missions, the album, the first win against a boss, and the first win of a level on Hard and Very Hard. They are only earned by playing, and never sold.
- **Paper people** you save are counted for every world, also when you lose. Eight of them bring one new resident to the town.
- **Losing** takes nothing away. After every loss in a row on the same level, hostiles fall 8% slower, up to four times.

| Win | Paper scraps | Materials | Gems |
|---|---|---|---|
| Normal | 1 time | 1, or 2 with three stars | 2 for the first win against a boss |
| Hard | 1.5 times | 3 | 1 for the first win on a level |
| Very Hard | 2 times | 4 | 2 for the first win on a level |

## Hard and Very Hard

- The boss of a world opens **Hard** for its five levels. A win on Hard opens **Very Hard** for that level.
- Hostiles have more hit points and come faster. The sheet before the level shows the magnet power that fits.
- Before Hard you pick 1 of 3 challenge cards, and before Very Hard 2 of 4. The cards on offer change after a round.
- Every difficulty has its own three stars. On the map, a level won on Hard turns orange, and one won on Very Hard turns red.

| Challenge card | What it does |
|---|---|
| Lights out | Light only near the magnet |
| Swarm | Twice as many hostiles, with slightly fewer hit points |
| Tough ones | No easy hostiles |
| Glue rain | Slow, but with more hit points |
| Full panic | The cat panics from the start |
| Small circle | The magnet reaches 20% less far |
| Light hands | Carry only 3 pieces |
| No pulse | The pulse button is off. Super mode still works |
| One card | Only the card in the first slot works |
| Glass city | The city takes double damage |

## Daily missions

- Three a day: an easy one (30 scraps), a medium one and a hard one (3 materials each). All three together give 2 gems and a stamp.
- Five stamps give 5 gems. The stamp card has no end date.
- New ones come at midnight on the phone's clock. One mission a day can be swapped for free.
- Gifts you did not take wait for you on the page. Only missions you can do now come up.
- Missions count in levels and in Endless Panic, also when you lose.

## Album of sleeping tools

- 24 tools on five pages. A tool nobody has met is only a shadow.
- Every tool has a card with a tip for using the real thing safely.
- Tools count in levels and in Endless Panic, also when you lose.
- Old saves know the tools of every level they have won. Each of those counts as one sleep.

| Star | Asleep | Boss | Prize | Prize for a boss |
|---|---|---|---|---|
| First | 10 times | 1 time | 20 scraps | 30 scraps |
| Second | 50 times | 3 times | 5 materials of its world | 8 materials |
| Third | 200 times | 10 times | 1 gem | 2 gems |

A full page brings 3 gems and a tidy place for those tools in the town: a pencil cup, a cutlery tray, a sewing tin, a toolbox or a garden shed.

## People town

The saved paper people live in a town that the player builds. Nothing in it ever goes away or gets sad, and nothing in it makes the magnet stronger.

- **Wishes:** every resident has five. Tap a house or its resident to see the wish and its recipe. **Make and give** puts it at the house and brings a heart. The first one of its kind needs the whole recipe, and one more only takes 2 materials.
- **Fifth heart:** a gift that nobody can make, and a short story.
- **New residents:** 8 saved paper people bring someone new, and you pick one of two. Worlds where you saved the most people come first. Astro and Drago are rare and move in for 10 gems each, in the shop.
- **Decorate:** walls, roof, door, two places in the yard, a hat and clothes. Everything you own can be used at every house, for free.
- **Song and light:** street lamps light up between 18:00 and 6:00 on the phone's clock.

| Stage | Hearts | Plots | New in town |
|---|---|---|---|
| 1. Small camp | 0 | 2 | The first street |
| 2. Little street | 6 | 4 | Street lamps |
| 3. Village | 16 | 6 | Balloon and rainbow |
| 4. Town | 26 | 9 | Fountain and music |
| 5. Festival | 40 | 12 | A stage, and everyone dances |

| Kind of thing | How many | Recipe | In the shop |
|---|---|---|---|
| Common | 37 | 60 scraps, 5 materials | 100 scraps |
| Special | 19 | 150 scraps, 10 materials | 240 scraps |
| Rare | 13 | 300 scraps, 15 materials, 5 gems | 9 gems |
| Gift of a resident | 12 | None | Never |
| Gift for a full album page | 5 | None | Never |

In the shop, 3 pieces of one material can be traded for 1 of another. Only the wheelbarrow, the greenhouse and the windmill need wood, so nobody wishes for something from the garden before it is open.

## Making the magnet stronger

Open **Upgrade** on the bar, or tap a level on the map and choose **Upgrade**.

| What | How to get it | What it does |
|---|---|---|
| Magnet power, the base damage | 100, 160, 220, then 280 scraps. One level from the start, one more after every boss | All metal, the ball's area and the pulse hit 1 harder |
| Boss prize | Win a boss level for the first time | Magnet power +1 and one more card slot |
| A new card | Pick one of three after the first win on a level | Goes into a free slot by itself |
| A higher card level | Pick the same card again, or pay 60 scraps for level 2 and 120 for level 3 | See the table below |

Only cards in a slot work. There are 3 slots, plus one for every sleeping boss. Scraps come from every win, also when you play an old level again, so nobody gets stuck.

| Card | Every level | Most levels |
|---|---|---|
| Big Magnet | Reach +8% | 3 |
| Wide Poles | Holds 2 more pieces | 3 |
| Heavy Shot | The first shot hits 1 harder | 3 |
| Ricochet | Metal bounces to 1 more hostile | 3 |
| Paper Fan | Everything falls 8% slower | 3 |
| Patch Tape | Each sleeper repairs the city a little | 3 |
| Little Battery | The pulse needs 2 sleepers fewer | 3 |
| Rubber Shield | Stings knock off no metal | 1 |
| Sticky Air | Hostiles inside your circle fall 15% slower | 3 |
| Boomerang | 1 thrown piece of every volley flies back | 3 |
| Paper Popper | 2 pieces of a ball fly on to more hostiles, 3 at level 2 | 2 |
| Static Spark | Every 5th hit zaps 2 more hostiles, then every 4th, then every 3rd | 3 |

Old saves keep everything: stickers became cards of the same level.

## Endless Panic

The mode for record hunters. It opens after the first boss, with the round button next to **Play**.

- **Everyone starts equal:** no bought power and no cards, apart from one card you pick at level 1.
- **Waves:** 24 seconds each. Every fifth wave is a boss (32 seconds), and after it the next world begins. After the fifth world, the first one comes back.
- **A skill after every wave:** magnet power or one of two cards. Skills last for this run only, and there is no slot limit.
- **Score gifts:** at 1,500, 4,500, 8,700, 13,800 points and so on. After the wave, pick 25% city repair, a full pulse, or double score for 20 seconds.
- **Twists:** from the second world on, two of every five waves have a special rule: Swarm, Only the tough ones, Glue rain, Lights out, or Full panic. The skill screen tells what comes next.
- **The end:** the run is over when the city falls, or when you choose **End run**. It pays 6 scraps per wave and 1 per 500 points. The record is saved after every wave.

Hostiles get tougher faster and faster, but the magnet grows by one skill per wave, so every run ends some day. They never fall more than 35% faster. From wave 15 on they get tougher faster still, because swing throws make a good player much stronger. The first three waves do less damage. All numbers are in `EndlessRules`.

| Score | Prize to keep |
|---|---|
| 5,000 | Fireworks for the city |
| 15,000 | Origami costume |
| 40,000 | Golden costume |
| 80,000 | Champion trophy |

### Online scores

The best score and the best wave go to Game Center. A **Scores** button shows up in Endless Panic when the player is signed in. Without Game Center the game plays the same, and the button stays away.

It needs a paid Apple Developer account:

1. In App Store Connect, make the app `com.derrymeiraldy.papercitypanic` and two leaderboards: `com.derrymeiraldy.papercitypanic.score` and `com.derrymeiraldy.papercitypanic.wave`. Both keep the highest whole number.
2. In Unity, switch on **Paper City Panic > Online Scores**. This adds Game Center to the next builds.
3. Build for iPhone as usual.

## Craft Table

Open **Craft** on the bar. Everything here only changes how the game looks. **For the town** has the 66 recipes of the People town. The rest of this chapter is about **City and magnet**.

| City | Scraps | | Magnet | Scraps |
|---|---|---|---|---|
| Flags | 30 | | Classic | Free |
| Paper Trees | 40 | | Patchwork | 80 |
| Street Lamps | 50 | | Two Poles | 100 |
| Paper Dolls | 60 | | Hero Cape | 150 |
| Kite | 70 | | | |
| Balloon | 80 | | | |
| Paper Plane | 90 | | | |
| Rainbow | 120 | | | |

- The first tap makes the item and uses it. Later taps switch it off and on. The magnet wears one costume at a time.
- **Prizes** with a star instead of a price come from a score in Endless Panic.
- Decorations have no face and no collider. In this game, angry eyes mean danger.
- **Trophies:** every boss you put to sleep goes on the shelf, with a tip for using that tool safely.

## Folders

| Folder | Holds |
|---|---|
| `Assets/Core` | Pure C# rules, without Unity |
| `Assets/Game` | The Unity layer: physics, touch, screens |
| `Assets/Items`, `Assets/Levels`, `Assets/Worlds`, `Assets/Crafts` | Data for items, levels, worlds and the Craft Table |
| `Assets/Art`, `Assets/Audio` | Pictures, sounds and music |
| `Assets/Text` | The Indonesian translation |
| `Assets/Settings` | `GameTuning` (feel), `GameArt` (shared pictures), `GameSounds` (sounds and volume) |
| `Assets/Plugins/iOS` | The short taps of the iPhone (Objective-C) |
| `Assets/Editor` | The iPhone build menu |
| `Assets/Tests` | Tests for Core (Test Runner > EditMode) |
| `Tools/Audio` | Scripts that build the sounds and the music |
| `vfx` | Designs and recipes for the Effekseer effects |

Main rules in Core: `ClumpLayout` (where metal sticks), `MagnetPower` (power), `VolleyPlanner` (sharing the metal), `FallRules` (how hostiles move), `LevelStars` (stars and scraps), `CardBook` (cards and slots), `BandRules` (paper bands), `IdleWatch` (the clever cat), `CraftBook` (crafted things), `EndlessRules` (waves, twists and gifts), `EndlessRun` (one run), `Tutorial` (lessons and hints), `TipBook` (tips shown once), `Campaign` (progress). `DifficultyRules` and `ChallengeSet` hold the numbers of Hard, Very Hard and the challenge cards, `Prize` and `Wallet` what a win brings, and `DailyMissions` the missions and the stamp card. `Town`, `Residents` and `TownGoods` hold the people, their wishes and every recipe, and `DailyShop` the offers of the day. `WordList` translates the text. `SwingMeter` and `SuperMeter` hold the rules of the swing throw and Super mode. `SwingShow` and `SuperShow` in the Unity layer draw them. `Visitors` sends the paper people and the magic ammo, at the moments that `VisitPlanner` picks. `ToolAlbum` counts the sleeping tools, and `SurprisePlan` picks the moment for `CitySurprise`. `TwinLink` is the ribbon between two twins. `BossPlan` holds the three parts of every boss fight, and `BossActs` shows them. `MysteryGift` holds the rules of the gifts, and `GiftBox` shows them. `ReleaseCoach` knows when a player needs the sign to let go. `ThrowGuide` shows it, with the empty sign, and `AmmoDots` counts the metal. `ShearsBeat` opens and closes the pruning shears. `ClawTheft` holds the rules of the garden claw, and `ClawLoot` shows what it stole. `DemoBook` remembers which demos were shown, `DemoCards` opens them, `DemoPicture` plays them, and `DemoText` has all their sentences.

In the Unity layer, a `RoundMode` says what a round is played for: `CampaignMode` for a level on the map, `EndlessMode` for a wave, and `TutorialMode` for the lessons. `TutorialCoach` leads the lessons, and all their sentences are in `TutorialText`.

`Scrapbook` holds the pages. A new page is built in the same scene while `PageTurner` shows a photo of the old one, so nothing has to load. `ScrapbookRules` in Core knows the order of the pages and where Back leads. Rounds, waves and the tutorial still load the scene again.

The size of the box is `Scale` in `PlayArea`. It moves the walls, the city and the camera, and it speeds up everything that falls. After a change, move the distances and speeds in `GameTuning` by the same share, or the levels get harder or easier.

## Add things without code

- **Ammo or a hostile:** make an **Item Definition** in `Assets/Items`, fill in its numbers and pictures, then add it to **Drops** in a level. For a hostile, give it a hurt picture, pick one of the fall patterns, place its paper bands, and set **Endless Hit Points** for Endless Panic. Give new ammo its white edge under **Rims**, one for each picture. A boss can drop small hostiles with **Minion**.
- **A level:** make a **Level Definition** in `Assets/Levels` and add it to a world. **Visitors** sets how many paper people come, and which magic ammo.
- **Magic ammo:** an **Item Definition** with a **Magic** kind. The numbers behind each kind are in `GameTuning`.
- **A hostile with a trick:** set **Split Into** and **Split Count** for a box that bursts open, **Is Twin** for a pair, **Is Thief** for a claw, or an **Open Picture** for shears. A new kind of hostile also needs a place in `ToolId` and `ToolAlbum`, and a name and a tip in `ToolText`.
- **A new feature:** give it a demo. Add it to the end of `DemoId`, write its lines in `DemoText`, draw its scene in `DemoPicture`, and call `ShowDemo` where it first shows up. For an item, switch on **Has Demo** and pick its card.
- **A mystery gift:** set **Gifts** in a level.
- **A boss:** pick a **Boss** kind and a **Weak Spot** in its item. The moves of every kind are in `BossPlan`.
- **A city surprise:** pick one under **Surprise** in the world, and switch on **Has Surprise** in a level.
- **A world:** make a **World Definition** in `Assets/Worlds` and add it to **Worlds** on the `Game` object. A world without levels shows as coming soon.
- **A decoration or a costume:** make a **Craft Item** in `Assets/Crafts` and add it to **Craft Items** on the `Game` object. Its file name is used in the save, so use letters and digits only, and do not rename it later.
- **Something for the town:** add it to the end of `TownGood`, give it a kind and a tier in `TownGoods`, and add its picture to `Assets/Settings/TownArt` at the same place in the list. Hats and clothes are drawn on the same sheet size as a resident, so they simply lie on top.
- **A picture or a sound:** overwrite the file with the same name, or set another one in the asset that uses it.

## Credits

- Sound effects: CC0 recordings by rubberduck and Kenney. The full list is in `Assets/Audio/SOURCES.md`.
- Music: written for this game, played with the FluidR3 GM sound font by Frank Wen (MIT).
- Font: Chewy (Apache 2.0). The license is in `Assets/Fonts`.
- Pictures: made for this project.

## Not done yet

- The Effekseer recipes in `vfx` have never been compiled, and the game does not use them. Their designs are built in Unity instead: `PaperEffects` for the levels and `PageBits` for the page turns.
- Online scores have not been tried with Game Center yet. That needs the paid account.
- Garden Crate and version 22.1 have only been tested in Unity, not on a phone.
