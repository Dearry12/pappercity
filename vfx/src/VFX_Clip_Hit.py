"""Single clip or coin striking a hostile: small paper star, metal glint, a few scraps."""
from _paper import *


def recipe():
    return effect('Clip_Hit', 'Clip Hit', 'hit', 'physical', .5, [
        glow('Anticipation', (255, 240, 200, 150), .45, life=3),
        burst('Paper star', YELLOW, 1.15, life=11, delay=2, angle=12),
        burst('Paper star core', CREAM, .62, life=8, delay=2, angle=-10),
        flash('Metal glint', WHITE, 1.5, life=4, delay=2, angle=20),
        radial_sparks('Metal sparks', 7, (255, 244, 214, 255), color_end=YELLOW, distance=(.6, 1.3), life=(8, 13), length=(.25, .5), width=.07, delay=2, gravity=.0015),
        scraps('Scraps', 6, CREAM, end=[[-.8, .8], [.1, 1.0], [-.2, .2]], life=(18, 25), delay=3),
    ], peak=.035, impact=.25, delivery=MELEE, design='A clip strikes: a small cut-paper star snaps open, metal glints, six scraps flutter down.')
