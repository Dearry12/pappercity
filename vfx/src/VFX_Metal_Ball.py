"""Metal ball impact: big two-tone paper star, radius cue, metal sparks, heavy scraps that fall."""
from _paper import *


def recipe():
    return effect('Metal_Ball', 'Metal Ball Impact', 'hit', 'physical', .8, [
        glow('Anticipation', (255, 220, 150, 170), .8, life=4),
        burst('Dark backing star', DARK, 3.1, life=16, delay=3, angle=8),
        burst('Orange star', ORANGE, 2.7, life=16, delay=3, angle=0),
        burst('Yellow star', YELLOW, 1.85, life=13, delay=3, angle=22),
        burst('Cream core', CREAM, 1.05, life=9, delay=3, angle=-14),
        flash('Contact flash', WHITE, 3.0, life=5, delay=3, angle=18),
        shock_ring('Area ring', CREAM, 1.4, life=13, delay=4, thickness=.16, blend='Blend'),
        *spark_burst('Metal sparks', 10, (255, 244, 214, 255), ORANGE, distance=(.9, 2.0), life=(10, 17), length=(.35, .7), delay=3),
        scraps('Orange scraps', 7, ORANGE, end=[[-1.5, 1.5], [.2, 1.7], [-.3, .3]], life=(28, 40), size=(.14, .28), delay=4, gravity=.0045),
        scraps('Cream scraps', 7, CREAM, end=[[-1.3, 1.3], [.0, 1.4], [-.3, .3]], life=(26, 38), size=(.1, .22), delay=5, gravity=.004),
    ], peak=.06, impact=.7, delivery=MELEE, screen=dict(shake=.5, flash_frames=1, flash='white', hitstop=.06),
        design='A lump of clips lands: a layered orange, yellow and cream paper star punches open, a thin ring shows the splash radius, scraps rain down.')
