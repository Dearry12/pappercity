"""A hostile falls asleep: soft puff, small paper stars, no attack flash."""
from _paper import *


def recipe():
    return effect('Sleep_Puff', 'Sleep Puff', 'status', 'calm', .85, [
        smoke('Soft puff', (255, 247, 234, 200), color_end=(200, 190, 230, 60), count=4, size=(.4, .7), life=(22, 30), speed=(.008, .016), rise=.0006),
        sprite('Paper stars', 'T_PaperBurst01', YELLOW, count=5, life=[26, 38], delay=3, size=[.14, .26], blend='Blend',
            rotation=[0, 0, [-30, 30]], spin=[0, 0, [-3, 3]], fade_in=2, fade_out=8, **spray([[-.6, .6], [.4, 1.2], [-.1, .1]])),
        scraps('Lilac scraps', 4, (185, 172, 255, 255), end=[[-.5, .5], [.2, .8], [-.1, .1]], life=(28, 40), size=(.08, .15), delay=4, gravity=.0015),
    ], peak=.08, impact=0, delivery=MELEE, design='The hostile dozes off: a soft paper puff and a few small stars float up, with no attack flash.')
