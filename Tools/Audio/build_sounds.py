"""Builds the Paper City Panic sound effects from real CC0 recordings. No synthetic sounds.

Run:  python3 Tools/Audio/build_sounds.py <source folder> <output folder>
The source folder holds the recordings as mono 16-bit 44100 Hz WAV files named <pack>__<title>.wav.
Packs, authors and links are listed in Assets/Audio/SOURCES.md.
Every sound is a few recordings cut, slowed down or sped up, filtered, layered and levelled.
Frequent sounds have three versions, so they do not get tiring.
"""
import sys
from pathlib import Path

import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, sosfilt

RATE = 44100
SOURCE, OUT = Path(sys.argv[1]), Path(sys.argv[2])
used = {}


def load(name):
    return wavfile.read(SOURCE / f"{name}.wav")[1].astype(np.float64) / 32768


def cut(name, volume=1.0, at=0.0, length=None, speed=1.0, low=0, high=0, fade_in=0.001, fade_out=0.05, lead=None, reverse=False):
    """One layer. It starts right where the recording starts to sound, or `lead` seconds before its peak.
    speed 0.5 is deeper and slower. volume applies after the peak is evened out."""
    sound = load(name)
    size = np.abs(sound)
    start = size.argmax() / RATE - lead if lead is not None else np.argmax(size > size.max() * 0.05) / RATE - 0.003
    sound = sound[int(max(0, start) * RATE):]
    if length:
        sound = sound[:int(length * speed * RATE) + 2]
    count = int((len(sound) - 1) / speed)
    sound = np.interp(np.arange(count) * speed, np.arange(len(sound)), sound)
    if reverse:
        sound = sound[::-1]
    if low:
        sound = sosfilt(butter(2, low, "high", fs=RATE, output="sos"), sound)
    if high:
        sound = sosfilt(butter(2, high, "low", fs=RATE, output="sos"), sound)
    time = np.arange(count) / RATE
    gain = np.minimum(1, np.minimum(time / fade_in, (count / RATE - time) / fade_out))
    return name, at, sound * gain * volume / (np.abs(sound).max() or 1)


def loudest(sound):
    """How loud the loudest 50 ms is: closer to what the ear hears than the peak."""
    size = int(0.05 * RATE)
    return max(np.sqrt(np.mean(sound[i:i + size] ** 2)) for i in range(0, max(1, len(sound) - size), size // 2))


def save(name, layers, target=0.2, peak=0.9, drive=0.0):
    """drive presses the peaks down, so hits sound thick instead of only louder."""
    sound = np.zeros(max(int(at * RATE) + len(part) for _, at, part in layers))
    for _, at, part in layers:
        first = int(at * RATE)
        sound[first:first + len(part)] += part
    if drive:
        sound = np.tanh(drive * sound / np.abs(sound).max())
    sound = sound * min(target / loudest(sound), peak / np.abs(sound).max())
    used[name] = sorted({layer[0] for layer in layers})
    wavfile.write(OUT / f"{name}.wav", RATE, (sound * 32767).astype(np.int16))


# ---------- Magnet ----------
# A clip snapping onto the pole: a tiny latch, then the ring of thin steel.
for i, (snap, ring) in enumerate([("rpg__metalLatch", "sfx__metal_02"), ("mw__metal_hit_05", "sfx__metal_11"), ("mw__hammer_04", "mw__metal_hit_02")], 1):
    save(f"stick_{i}", [cut(snap, 1.0, length=0.09, speed=1.25, low=900, lead=0.002, fade_out=0.05), cut(ring, 0.45, 0.004, length=0.16, speed=1.3, low=1500, lead=0.002, fade_out=0.12)], 0.13, 0.7)

# Letting go: paper flicks past and the metal leaves the pole.
for i, (flick, air) in enumerate([("rpg__bookFlip3", "rpg__cloth4"), ("rpg__bookFlip2", "rpg__cloth2"), ("rpg__bookFlip3", "rpg__cloth1")], 1):
    save(f"throw_{i}", [cut(air, 1.0, length=0.16, speed=1.8, low=250, fade_in=0.01, fade_out=0.08), cut(flick, 0.6, 0.01, length=0.12, speed=1.3 + 0.1 * i, low=600, lead=0.01), cut("mw__metal_hit_05", 0.25, length=0.05, speed=1.4, low=1500, lead=0.001)], 0.14, 0.7)

# ---------- Hits ----------
for i, (metal, body) in enumerate([("mw__metal_hit_04", "sfx__hit_01"), ("mw__metal_hit_02", "sfx__hit_02"), ("sfx__metal_02", "sfx__shot_02")], 1):
    save(f"hit_{i}", [cut(metal, 0.9, length=0.2, lead=0.002, low=500, fade_out=0.14), cut(body, 0.8, length=0.13, lead=0.002, speed=0.9, fade_out=0.08), cut("rpg__bookPlace3", 0.6, length=0.12, lead=0.004)], 0.24, drive=1.8)

# The ball: a heavy cardboard thump, a clang, then clips and coins raining down.
for i, (slam, clang, rain) in enumerate([("sfx__slam_03", "mw__metal_hit_03", "rpg__handleCoins"), ("sfx__slam_02", "mw__metal_hit_01", "mw__metal_falling_02"), ("sfx__hit_04", "mw__metal_hit_03", "mw__keys_06")], 1):
    save(f"ball_hit_{i}", [cut(slam, 1.0, length=0.38, lead=0.005, speed=0.8, fade_out=0.25), cut("mw__wood_hit_09", 0.8, length=0.2, lead=0.004, speed=0.8), cut(clang, 0.8, length=0.35, lead=0.003, speed=0.85, low=250, fade_out=0.25), cut("mw__metal_hit_04", 0.5, length=0.15, lead=0.001, low=900), cut(rain, 0.38, 0.09, length=0.6, low=1200, fade_out=0.35)], 0.4, 0.95, drive=2.4)

# Falling asleep: a cork pops onto the point, then one soft little bell.
for i, (pop, speed) in enumerate([("sfx__plop_01", 1.0), ("sfx__plop_02", 1.15), ("sfx__plop_01", 1.2)], 1):
    save(f"sleep_{i}", [cut(pop, 1.0, length=0.16, speed=speed, lead=0.006, fade_out=0.08), cut("sfx__bell_02", 0.28, 0.05, length=0.42, speed=0.8 + 0.06 * i, lead=0.002, low=700, high=6500, fade_out=0.35)], 0.17, 0.8)

# The city is cut: the blade closes, paper rips, cardboard gives in.
for i, (rip, blade) in enumerate([("sfx__paper_01", "rpg__knifeSlice"), ("sfx__paper_03", "rpg__knifeSlice2"), ("sfx__paper_04", "rpg__knifeSlice")], 1):
    save(f"tear_{i}", [cut(blade, 0.6, length=0.25, speed=1.1, lead=0.03, low=1200, fade_out=0.15), cut(rip, 1.0, 0.02, length=0.5, speed=0.9, lead=0.09, low=300, fade_out=0.25), cut("sfx__paper_02", 0.6, 0.06, length=0.45, speed=0.8, lead=0.06, fade_out=0.25), cut("sfx__door_close_04", 0.7, 0.03, length=0.25, speed=0.85, lead=0.005, high=900, fade_out=0.18)], 0.32, 0.95, drive=1.8)

# ---------- Trouble ----------
for i, spring in enumerate(["sfx__spring_06", "sfx__spring_04", "sfx__spring_09"], 1):
    save(f"hurt_{i}", [cut("mw__metal_hit_01", 0.9, length=0.12, lead=0.002, speed=0.85), cut("sfx__hit_03", 0.7, length=0.18, lead=0.003), cut(spring, 0.8, 0.02, length=0.35, speed=1.1, fade_out=0.2)], 0.28, drive=1.8)
save("stun", [cut("sfx__pot_01", 1.0, length=0.3, lead=0.004, speed=0.8), cut("sfx__spring_01", 0.9, 0.04, length=1.1, speed=0.85, fade_out=0.5), cut("sfx__bell_01", 0.25, 0.25, length=0.8, speed=0.7, low=600, fade_out=0.5), cut("sfx__bell_01", 0.18, 0.55, length=0.8, speed=0.62, low=600, fade_out=0.5)], 0.26, drive=1.4)
# The cat's paw brushes over the edge of the box.
for i, (scrape, tap) in enumerate([("rpg__handleSmallLeather2", "sfx__wooden_01"), ("rpg__clothBelt2", "rpg__bookPlace2"), ("rpg__beltHandle2", "rpg__bookPlace1")], 1):
    save(f"warning_{i}", [cut(tap, 1.0, length=0.14, lead=0.005, speed=1.1, high=2500), cut(scrape, 0.35, 0.06, length=0.22, high=6000, fade_out=0.12)], 0.1, 0.6)
save("panic", [layer for n in range(6) for layer in (cut("sfx__bell_01", 1.0 if n % 2 else 0.8, n * 0.13, length=0.3, speed=1.0 if n % 2 else 0.85, lead=0.002, low=500, fade_out=0.22), cut("sfx__spring_03", 0.3, n * 0.13, length=0.1, lead=0.002))], 0.24, drive=1.5)

# ---------- Magnet pulse ----------
save("pulse_ready", [cut("sfx__bell_02", 0.8, length=0.45, speed=0.8, lead=0.002, low=500, fade_out=0.35), cut("sfx__bell_02", 1.0, 0.12, length=0.55, speed=1.07, lead=0.002, low=500, fade_out=0.45), cut("rpg__metalLatch", 0.4, length=0.08)], 0.17, 0.8)
save("pulse", [cut("rpg__cloth1", 0.5, length=0.25, speed=1.2, reverse=True, fade_in=0.15, low=150), cut("sfx__gong_02", 1.0, 0.16, length=1.1, speed=0.75, lead=0.004, fade_out=0.8), cut("sfx__spring_05", 0.6, 0.16, length=0.55, speed=0.8, fade_out=0.35), cut("rpg__clothBelt", 0.5, 0.18, length=0.5, speed=0.6, lead=0.05, low=200, fade_out=0.3), cut("mw__metal_falling_01", 0.4, 0.3, length=0.9, lead=0.35, low=900, fade_out=0.5)], 0.38, 0.95, drive=2.0)

# ---------- Screens ----------
for i, tap in enumerate(["rpg__bookPlace3", "rpg__bookPlace1", "rpg__bookPlace3"], 1):
    save(f"ui_tap_{i}", [cut(tap, 1.0, length=0.1, speed=1.25 + 0.08 * i, lead=0.004), cut("sfx__switch_01", 0.4, length=0.04, lead=0.002)], 0.14, 0.7)
save("ui_open", [cut("rpg__bookFlip2", 1.0, length=0.36, speed=1.05), cut("rpg__bookOpen", 0.6, 0.02, length=0.12)], 0.15, 0.7)
save("sticker", [cut("sfx__paper_02", 0.8, length=0.28, lead=0.2, speed=1.3, fade_out=0.05), cut("sfx__plop_02", 0.9, 0.24, length=0.1, lead=0.004), cut("rpg__bookPlace2", 0.8, 0.24, length=0.14, lead=0.005), cut("sfx__bell_02", 0.3, 0.27, length=0.5, lead=0.002, low=500, fade_out=0.4)], 0.2, 0.85)
# Stars land one after another; the game raises the pitch for each.
save("star", [cut("rpg__bookPlace1", 0.7, length=0.12, lead=0.004), cut("sfx__bell_02", 1.0, length=0.5, speed=0.9, lead=0.002, low=500, fade_out=0.42), cut("sfx__metal_02", 0.3, length=0.1, speed=1.3, lead=0.002, low=2000)], 0.18, 0.8)
save("dive", [cut("rpg__drawKnife2", 1.0, length=0.3, speed=1.1, low=700, fade_out=0.15), cut("rpg__cloth4", 0.8, 0.05, length=0.25, speed=1.3, low=200)], 0.16, 0.7)

for name in used:
    print(name, "|", ", ".join(used[name]))
