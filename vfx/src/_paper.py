"""Shared palette and paper-scrap layers for Paper City Panic."""
from vfxkit.primitives import *

CREAM = (255, 247, 234, 255)
YELLOW = (255, 209, 102, 255)
ORANGE = (255, 122, 61, 255)
RED = (240, 57, 77, 255)
BLUE = (58, 160, 255, 255)
GREEN = (60, 201, 156, 255)
PURPLE = (91, 85, 196, 255)
DARK = (42, 28, 63, 255)


def scraps(name, count, color, end, life, size=(.1, .22), delay=0, gravity=.004, texture='T_PaperScrap01', **kw):
    """Flat paper pieces: burst fast, hang, then flutter down while tumbling in 3D."""
    return sprite(name, texture, color, count=count, life=list(life), delay=delay, blend='Blend', billboard='Fixed',
        rotation=[[-60, 60], [-60, 60], [-180, 180]], spin=[[-7, 7], [-9, 9], [-6, 6]], size=list(size), size_end=[size[0] * .7, size[1] * .7],
        forces=[dict(type='Gravity', gravity=[0, -gravity, 0]), dict(type='Turbulence', power=.002, scale=3)],
        fade_in=0, fade_out=5, **spray(end)) | kw


def burst(name, color, size, life, delay=0, angle=0, **kw):
    """Cut-paper star: snaps open, holds, then is eaten from its thin points."""
    return sprite(name, 'T_PaperBurst01', color, life=life, delay=delay, size=size, size_curve=[[0, .35], [22, 1.06], [45, 1], [100, 1.04]],
        rotation=[0, 0, angle], billboard='Billboard', blend='Blend', alpha_texture='T_NoiseTile01', cutoff=dict(start=0, end=1, easing='EaseInQuadratic'),
        fade_in=0, fade_out=2) | kw
