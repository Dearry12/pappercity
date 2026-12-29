"""Magnet pulse: field lines gather, then arcs sweep outward and lift scraps."""
from _paper import *


def recipe():
    field = (143, 240, 255, 255)
    return effect('Magnet_Pulse', 'Magnet Pulse', 'element', 'magnet', 1.1, [
        motes('Gather', 10, field, size=(.06, .12), life=(8, 11), distance=(-1.4, -.8), radius=(1.0, 1.5)),
        glow('Pole charge', (143, 240, 255, 180), 1.0, life=12),
        flash('Release glint', WHITE, 2.2, life=5, delay=11, angle=90),
        *[shock_ring(f'Field ring {i + 1}', c, r, life=l, delay=11 + i * 5, thickness=t, blend='Blend')
          for i, (c, r, l, t) in enumerate(((CREAM, 3.6, 24, .13), (field, 3.0, 24, .2), (RED, 2.4, 22, .16)))],
        wisps('Field arcs', field, 2.4, count=5, width=.16, sweep=(20, 110), life=(20, 28), delay=12, tilt=((-8, 8), (-8, 8), (0, 360))),
        scraps('Lifted cream', 8, CREAM, end=[[-2.2, 2.2], [.8, 3.2], [-.2, .2]], life=(34, 48), size=(.12, .24), delay=13, gravity=.002),
        scraps('Lifted red', 6, RED, end=[[-1.8, 1.8], [.8, 2.8], [-.2, .2]], life=(32, 46), size=(.1, .2), delay=14, gravity=.002),
    ], attach='caster', peak=.19, impact=.5, delivery=SELF, screen=dict(shake=.55, flash_frames=0, hitstop=0),
        design='The magnet draws light in, then three paper-thin rings and broken field arcs sweep out and lift scraps.')
