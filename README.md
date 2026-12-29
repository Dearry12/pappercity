<p align="center">
  <img src="Docs/images/logo.png" alt="Paper City Panic" width="420">
</p>

<p align="center">
  A portrait phone game about a living magnet that protects a paper city from sharp things.
</p>

<p align="center">
  <img src="Docs/images/let-go.jpg" alt="The magnet holds two paper clips next to a pushpin, with the sign LET GO!" width="23%">
  <img src="Docs/images/boss.jpg" alt="The Pincushion King behind a ring of needles" width="23%">
  <img src="Docs/images/garden.jpg" alt="The Old Rake sweeps above Garden Crate" width="23%">
  <img src="Docs/images/map.jpg" alt="The world map with five boxes" width="23%">
</p>

A cat keeps knocking pushpins, scissors and other sharp things into a cardboard box, and there is a paper city inside. Drag the magnet to collect metal from the roofs, get close, and let go. The metal puts the tools to sleep before they cut the city.

The game is for all ages. Nobody gets hurt: tools only fall asleep, and every one of them comes with a tip for using the real thing safely.

## What is in it

- **Five worlds, 25 levels:** a shoebox, a pizza box, a sewing box, a moving box and a garden crate. Every world has its own hostiles, metal, music and boss.
- **Bosses in three parts:** each one has its own moves and a weak spot that only opens now and then.
- **Endless Panic:** wave after wave, with a new skill after each one.
- **Hard and Very Hard,** with challenge cards that change the rules.
- **Things to collect:** Magnet Cards, an album of 24 sleeping tools, daily missions, and costumes for the magnet.
- **People town:** save paper people, give them a house, and make what they wish for.
- **English and Indonesian.**

Gems and materials are only earned by playing. There is nothing to buy with real money.

## How to play

1. **Hold and drag** over the roofs. Metal sticks to the magnet.
2. **Get close** to a hostile, until the circle turns green.
3. **Let go.** The metal flies out by itself.

Tough hostiles need several pieces at once. Used metal lands on the roofs, so keep moving.

## Run it

1. Clone the project:
   ```
   git clone https://github.com/Dearry12/pappercity.git
   ```
2. Open the folder in **Unity 6000.7.1f1**. The first import takes a few minutes.
3. Open `Assets/Scenes/Prototype.unity`, pick a portrait ratio such as 9:19.5 in the Game window, and press Play.

To build for an iPhone, see [Try it on an iPhone](Docs/DEVELOPMENT.md#try-it-on-an-iphone).

## How it is built

- Unity 6 with URP 2D, the Input System and uGUI
- `Assets/Core` holds the rules in plain C#, without Unity, so they can be tested on their own. There are 207 test cases in `Assets/Tests`.
- `Assets/Game` holds the Unity layer: physics, touch, effects and screens.
- Items, levels and worlds are assets, so new ones need no new code.
- All pictures and music were made for this game.

The [development guide](Docs/DEVELOPMENT.md) explains every rule and number, the folders, and how to add a level, a hostile or a world.

## Status

Version 23. All five worlds can be played from start to finish. Next is a test with new players on a phone.

## Credits

- **Game:** Derry Meiraldy
- **Sound effects:** CC0 recordings by rubberduck and Kenney, listed in [SOURCES.md](Assets/Audio/SOURCES.md)
- **Music:** played with the FluidR3 GM sound font by Frank Wen (MIT)
- **Font:** Chewy (Apache 2.0)
