"""A blade cuts the paper city: a sharp slit, torn strips thrown up, scraps drifting down."""
from _paper import *


def recipe():
    return effect('Paper_Tear', 'Paper Tear', 'hit', 'physical', .95, [
        slice_line('Cut line', CREAM, 2.0, width=.07, angle=8, life=9, delay=1),
        burst('Torn burst', RED, 1.5, life=10, delay=2, angle=5),
        burst('Torn burst core', CREAM, .85, life=8, delay=2, angle=-18),
        scraps('Torn strips', 6, CREAM, end=[[-1.0, 1.0], [.8, 1.9], [-.2, .2]], life=(34, 48), size=(.28, .48), delay=2, gravity=.0045, texture='T_PaperStrip01'),
        scraps('Red scraps', 6, RED, end=[[-1.2, 1.2], [.5, 1.6], [-.2, .2]], life=(30, 44), size=(.1, .2), delay=3, gravity=.004),
        scraps('Blue scraps', 5, BLUE, end=[[-1.1, 1.1], [.4, 1.4], [-.2, .2]], life=(32, 46), size=(.1, .2), delay=4, gravity=.0035),
        smoke('Paper dust', (240, 232, 220, 130), count=3, size=(.4, .65), life=(18, 24), delay=3),
    ], peak=.03, impact=.45, delivery=MELEE, screen=dict(shake=.4, flash_frames=0, hitstop=0),
        design='A blade cuts a paper roof: one bright slit, torn strips jump up and drift down with coloured scraps.')
