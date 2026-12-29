"""Paper City Panic music. The notes are written here and played with sampled instruments
from the FluidR3 GM sound font (Frank Wen, MIT license).

Needs fluidsynth, ffmpeg, numpy, scipy and mido.
Run:  python3 Tools/Audio/build_music.py <output folder> [piece ...]
"""
import random
import subprocess
import sys
import tempfile
import warnings
from pathlib import Path

import mido
import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, fftconvolve, sosfilt

warnings.simplefilter("ignore")
FONT = "/usr/share/sounds/sf2/FluidR3_GM.sf2"
RATE = 44100
OUT = Path(sys.argv[1])
TEMP = Path(tempfile.mkdtemp())

GLOCK, BOX, MARIMBA, XYLO, ACCORDION, NYLON, STEEL, BASS, PIZZ, CLARINET, FLUTE, WHISTLE, TUBA, BASSOON = \
    9, 10, 12, 13, 21, 24, 25, 32, 45, 71, 73, 78, 58, 70
DRUMS = -1
KICK, STICK, CLAP, SHAKER, TAMBOURINE, HIGH_BLOCK, LOW_BLOCK, TRIANGLE, CRASH = 36, 37, 39, 70, 54, 76, 77, 81, 49

CHORDS = {
    "C": (36, (60, 64, 67)), "Dm": (38, (62, 65, 69)), "Em": (40, (59, 64, 67)), "F": (41, (60, 65, 69)),
    "G": (43, (59, 62, 67)), "Am": (45, (60, 64, 69)), "E": (40, (59, 64, 68)), "A": (45, (61, 64, 69)),
    "D": (38, (62, 66, 69)), "Bb": (46, (58, 62, 65)), "Gm": (43, (58, 62, 67)), "G7": (43, (59, 65, 67)),
}


class Song:
    """Times and lengths are in beats."""

    def __init__(self, tempo, beats, key=0, seed=1):
        self.beat, self.beats, self.key = 60 / tempo, beats, key
        self.random = random.Random(seed)
        self.notes = []

    def note(self, instrument, time, pitch, length, volume):
        start = max(0, time * self.beat + self.random.gauss(0, 0.005))
        volume = int(max(10, min(122, volume + self.random.gauss(0, 4))))
        shift = 0 if instrument == DRUMS else self.key
        self.notes.append((start, length * self.beat, instrument, pitch + shift, volume))

    def melody(self, instrument, start, notes, volume, octave=0, short=0.9):
        """notes: (pitch or None, length) pairs."""
        time = start
        for pitch, length in notes:
            if pitch is not None:
                self.note(instrument, time, pitch + octave, length * short, volume + (6 if time % 2 == 0 else 0))
            time += length

    def rhythm(self, sound, start, end, bar, hits):
        """hits: (beat, volume) pairs, repeated every bar."""
        for time in np.arange(start, end, bar):
            for beat, volume in hits:
                self.note(DRUMS, time + beat, sound, 0.2, volume)


def write_midi(song, path, rounds):
    file = mido.MidiFile(ticks_per_beat=960)
    track = mido.MidiTrack()
    file.tracks.append(track)
    instruments = sorted({note[2] for note in song.notes if note[2] != DRUMS})
    channels = {instrument: i if i < 9 else i + 1 for i, instrument in enumerate(instruments)}
    channels[DRUMS] = 9
    events = [(0, 0, mido.Message("program_change", channel=channels[i], program=i)) for i in instruments]
    sides = [64, 44, 84, 52, 76, 60, 70, 48]
    events += [(0, 1, mido.Message("control_change", channel=channels[i], control=10, value=sides[n % 8])) for n, i in enumerate(instruments)]
    for turn in range(rounds):
        for start, length, instrument, pitch, volume in song.notes:
            begin = start + turn * song.beats * song.beat
            events.append((begin, 3, mido.Message("note_on", channel=channels[instrument], note=pitch, velocity=volume)))
            events.append((begin + length, 2, mido.Message("note_off", channel=channels[instrument], note=pitch)))
    last = 0
    for time, _, message in sorted(events, key=lambda event: (event[0], event[1])):
        tick = round(time * 1920)
        track.append(message.copy(time=tick - last))
        last = tick
    file.save(path)


def small_room(length=0.7):
    """A short, dry echo: the music plays inside a cardboard box."""
    noise = np.random.default_rng(3).normal(size=(int(length * RATE), 2))
    time = np.arange(len(noise)) / RATE
    echo = sosfilt(butter(2, [250, 5000], "band", fs=RATE, output="sos"), noise * np.exp(-time * 6.9 / length)[:, None], axis=0)
    return echo / np.sqrt((echo ** 2).sum(0))


def render(name, song, is_loop, loudness, wet=0.16):
    base = TEMP / name
    write_midi(song, f"{base}.mid", 2 if is_loop else 1)
    subprocess.run(["fluidsynth", "-ni", "-q", "-R", "0", "-C", "0", "-g", "0.5", "-r", str(RATE), "-O", "float", "-T", "wav", "-F", f"{base}.raw.wav", FONT, f"{base}.mid"], check=True, capture_output=True)
    sound = wavfile.read(f"{base}.raw.wav")[1].astype(np.float64)
    size = round(song.beats * song.beat * RATE)
    total = size * 2 if is_loop else size + 2 * RATE
    sound = np.pad(sound[:total], ((0, max(0, total - len(sound))), (0, 0)))
    room = small_room()
    echo = np.stack([fftconvolve(sound[:, c], room[:, c])[:total] for c in (0, 1)], 1)
    sound = sosfilt(butter(2, 40, "high", fs=RATE, output="sos"), sound + echo * wet, axis=0)
    if is_loop:
        # The second round already holds the echo of the first, so the loop has no seam.
        fade = np.linspace(0, 1, int(0.03 * RATE))[:, None]
        before = sound[size - len(fade):size].copy()
        sound = sound[size:size * 2].copy()
        sound[-len(fade):] = sound[-len(fade):] * (1 - fade) + before * fade
    else:
        sound[-RATE:] *= np.linspace(1, 0, RATE)[:, None]
    wavfile.write(f"{base}.wav", RATE, sound.astype(np.float32))
    report = subprocess.run(["ffmpeg", "-hide_banner", "-i", f"{base}.wav", "-af", "ebur128", "-f", "null", "-"], capture_output=True, text=True).stderr
    sound *= 10 ** ((loudness - float(report.rsplit("I:", 1)[1].split("LUFS")[0])) / 20)
    over = np.abs(sound) > 0.7
    sound = np.where(over, np.sign(sound) * (0.7 + 0.2 * np.tanh((np.abs(sound) - 0.7) / 0.2)), sound)
    if is_loop:
        wavfile.write(f"{base}.wav", RATE, sound.astype(np.float32))
        subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", f"{base}.wav", "-c:a", "libvorbis", "-q:a", "5", str(OUT / f"{name}.ogg")], check=True)
    else:
        wavfile.write(OUT / f"{name}.wav", RATE, (sound * 32767).astype(np.int16))
    print(f"{name}: {len(sound) / RATE:.1f} s, peak {np.abs(sound).max():.2f}")


# The Paper City theme. Every piece uses it in its own way.
THEME_A = [(67, 1), (64, .5), (67, .5), (72, 1), (71, .5), (69, .5), (67, 1), (64, 1), (None, 2),
           (65, 1), (62, .5), (65, .5), (69, 1), (67, .5), (65, .5), (64, 3), (None, 1)]
THEME_B = [(69, 1), (72, .5), (69, .5), (67, 1), (64, 1), (65, 1), (69, .5), (65, .5), (64, 2),
           (62, .5), (64, .5), (65, .5), (67, .5), (69, 1), (71, 1), (72, 2), (None, 2)]
CHORDS_A = ["C", "C", "Dm", "C"]
CHORDS_B = ["Am", "F", "G", "C"]


def comp(song, instrument, start, chords, beats, hits, volume):
    for i, name in enumerate(chords):
        for beat, length in hits:
            for pitch in CHORDS[name][1]:
                song.note(instrument, start + i * beats + beat, pitch, length, volume)


def bass(song, instrument, start, chords, beats, steps, volume):
    """steps: (beat, half steps above the root, length)."""
    for i, name in enumerate(chords):
        for beat, step, length in steps:
            song.note(instrument, start + i * beats + beat, CHORDS[name][0] + step, length, volume)


def menu():
    """Calm and curious: a music box on the shelf, nylon guitar and a clarinet that joins later."""
    song = Song(96, 64, key=0, seed=2)
    order = [CHORDS_A, CHORDS_B, CHORDS_A, CHORDS_B]
    for part, chords in enumerate(order):
        start = part * 16
        for i, name in enumerate(chords):
            root, notes = CHORDS[name]
            for beat, pitch in ((0, root + 12), (.5, notes[0]), (1, notes[1]), (1.5, notes[2]), (2, notes[1]), (2.5, notes[0]), (3, notes[2]), (3.5, notes[1])):
                song.note(NYLON, start + i * 4 + beat, pitch, 1.2, 56)
        bass(song, BASS, start, chords, 4, [(0, 0, 1.6), (2.5, 7, 1)], 62)
        song.rhythm(SHAKER, start, start + 16, 1, [(0, 34), (.5, 24)])
    song.melody(BOX, 0, THEME_A, 76, 12)
    song.melody(BOX, 16, THEME_B, 74, 12)
    song.melody(CLARINET, 32, THEME_A, 62, 0)
    song.melody(GLOCK, 34, [(79, .5), (76, .5), (None, 7), (77, .5), (74, .5)], 42, 12)
    song.melody(CLARINET, 48, THEME_B, 62, 0)
    song.melody(BOX, 48, THEME_B, 56, 24)
    song.rhythm(STICK, 32, 64, 4, [(1, 40), (3, 40)])
    return song, True, -20


def shoebox():
    """Shoebox City: tiptoe pizzicato, marimba and wood blocks, like office tools sneaking about."""
    song = Song(126, 96, key=2, seed=3)
    parts = [CHORDS_A, CHORDS_A, CHORDS_B, ["Am", "Dm", "G", "C"], ["Am", "E", "Am", "E"], ["F", "C", "Dm", "G"]]
    for part, chords in enumerate(parts):
        start = part * 16
        bass(song, PIZZ, start, chords, 4, [(0, 12, .5), (1, 19, .4), (2, 12, .5), (3, 19, .4), (3.5, 16 if chords[0] != "Am" else 15, .3)], 88)
        bass(song, BASS, start, chords, 4, [(0, 0, .8), (2, 0, .8)], 66)
        comp(song, MARIMBA, start, chords, 4, [(.5, .3), (1.5, .3), (2.5, .3), (3.5, .3)], 50)
        song.rhythm(HIGH_BLOCK, start, start + 16, 4, [(0, 44), (1.5, 58), (3, 50)])
        song.rhythm(LOW_BLOCK, start, start + 16, 4, [(1, 44), (2.5, 52)])
        song.rhythm(SHAKER, start, start + 16, 1, [(0, 40), (.25, 22), (.5, 32), (.75, 22)])
        song.rhythm(KICK, start, start + 16, 4, [(0, 70), (2, 60)])
        song.rhythm(CLAP, start, start + 16, 4, [(1, 38), (3, 42)])
    song.melody(XYLO, 0, THEME_A, 78, 12, 0.6)
    song.melody(BASSOON, 16, THEME_A, 74, -12, 0.6)
    song.melody(XYLO, 20, [(None, 2), (79, .5), (76, .5), (79, 1), (None, 4), (77, .5), (76, .5), (74, 1)], 60, 12, 0.5)
    song.melody(CLARINET, 32, THEME_B, 78, 0, 0.7)
    song.melody(XYLO, 48, THEME_B, 74, 12, 0.6)
    song.melody(CLARINET, 48, THEME_B, 60, 0, 0.7)
    sneaky = [(69, .5), (None, .5), (72, .5), (None, .5), (71, .5), (72, .5), (71, .5), (69, .5), (68, .5), (None, .5), (71, .5), (None, .5), (64, 1), (None, 1)]
    song.melody(BASSOON, 64, sneaky + sneaky, 80, -12, 0.7)
    song.melody(XYLO, 72, sneaky, 62, 12, 0.5)
    song.melody(XYLO, 80, [(77, 1), (76, .5), (77, .5), (79, 2), (76, 1), (72, 1), (74, 2), (74, .5), (76, .5), (77, .5), (79, .5), (81, .5), (83, .5), (79, 1)], 78, 12, 0.6)
    song.note(DRUMS, 0, CRASH, 1, 44)
    return song, True, -19


def pizza():
    """Pizza Box Town: a fast tarantella in triplets with accordion, plucked strings and tambourine."""
    song = Song(148, 96, key=0, seed=4)
    third = 1 / 3
    minor = ["Am", "Am", "E", "Am", "Dm", "Am", "E", "Am"]
    major = ["F", "C", "G", "C", "F", "C", "E", "Am"]
    turn = [(69, 2 * third), (71, third), (72, 2 * third), (71, third)]
    first = [(76, third), (75, third), (76, third), (77, third), (76, third), (74, third), (72, 2 * third), (69, third), (69, 1),
             (72, third), (71, third), (72, third), (74, third), (72, third), (71, third), (69, 2 * third), (64, third), (64, 1),
             (71, third), (70, third), (71, third), (72, third), (71, third), (69, third), (68, 2 * third), (64, third), (68, 2 * third), (71, third), *turn, (69, 1), (None, 1)]
    second = [(74, third), (73, third), (74, third), (77, third), (76, third), (74, third), (72, 1), (69, 1),
              (72, third), (71, third), (72, third), (76, third), (74, third), (72, third), (69, 1), (64, 1),
              (68, third), (69, third), (71, third), (72, third), (71, third), (69, third), (68, 2 * third), (71, third), (76, 1), (69, 1), (64, 1), (69, 1), (None, 1)]
    chorus = [(72, 2 * third), (69, third), (72, 1), (77, 2 * third), (76, third), (74, 1), (76, 2 * third), (72, third), (67, 1), (76, 2), (74, 2 * third), (71, third), (74, 1), (79, 2 * third), (77, third), (74, 1), (76, 2), (72, 2)]
    ending = [(72, 2 * third), (69, third), (72, 1), (77, 2 * third), (76, third), (74, 1), (76, 2 * third), (72, third), (67, 1), (72, 2), (71, third), (72, third), (71, third), (68, 1), (64, 1), (71, 1), (69, 2), (None, 2)]
    for part, chords in enumerate([minor, minor, major]):
        start = part * 32
        bass(song, BASS, start, chords, 4, [(0, 0, .8), (1, 7, .6), (2, 0, .8), (3, 7, .6)], 78)
        comp(song, STEEL, start, chords, 4, [(b + t, .25) for b in range(4) for t in (third, 2 * third)], 46)
        song.rhythm(TAMBOURINE, start, start + 32, 1, [(0, 58), (third, 30), (2 * third, 44)])
        song.rhythm(KICK, start, start + 32, 2, [(0, 66)])
        song.rhythm(CLAP, start, start + 32, 2, [(1, 44)])
    song.melody(ACCORDION, 0, first + second, 76, 0, 0.85)
    song.melody(NYLON, 32, first + second, 92, 0, 0.8)
    song.melody(FLUTE, 32, first + second, 58, 12, 0.7)
    song.melody(ACCORDION, 64, chorus + ending, 82, 0, 0.9)
    song.melody(NYLON, 64, chorus + ending, 70, 12, 0.7)
    comp(song, ACCORDION, 32, minor, 4, [(1, .3), (3, .3)], 40)
    song.note(DRUMS, 0, CRASH, 1, 48)
    return song, True, -19


def sewing():
    """Sewing Box Village: a neat little waltz, stitched from plucked strings, music box and clarinet."""
    song = Song(152, 96, key=5, seed=7)
    first = [(67, 2), (64, 1), (72, 2), (71, 1), (69, 1), (71, 1), (69, 1), (67, 3),
             (65, 2), (62, 1), (69, 2), (67, 1), (65, 1), (67, 1), (65, 1), (64, 3)]
    second = [(69, 2), (72, 1), (76, 2), (74, 1), (72, 1), (74, 1), (72, 1), (69, 3),
              (67, 1), (69, 1), (71, 1), (74, 2), (71, 1), (72, 3), (None, 3)]
    chords = [["C", "C", "Am", "C", "Dm", "Dm", "G7", "C"], ["C", "C", "Am", "C", "Dm", "Dm", "G7", "C"],
              ["F", "C", "F", "Am", "G", "G7", "C", "C"], ["F", "C", "F", "Am", "G", "G7", "C", "C"]]
    for part, names in enumerate(chords):
        start = part * 24
        bass(song, PIZZ, start, names, 3, [(0, 12, .8)], 86)
        bass(song, BASS, start, names, 3, [(0, 0, 1.6)], 62)
        comp(song, NYLON, start, names, 3, [(1, .5), (2, .5)], 52)
        song.rhythm(SHAKER, start, start + 24, 3, [(0, 34), (1, 24), (1.5, 18), (2, 28), (2.5, 18)])
        song.rhythm(HIGH_BLOCK, start, start + 24, 6, [(1, 44), (2, 38), (4, 44), (5, 50), (5.5, 40)])
        song.rhythm(TRIANGLE, start, start + 24, 12, [(0, 40)])
    song.melody(BOX, 0, first, 84, 12, 0.8)
    song.melody(CLARINET, 24, first, 74, 0, 0.8)
    song.melody(BOX, 24, [(None, 9), (79, 1), (76, 1), (72, 1), (None, 9), (76, 1), (74, 1), (72, 1)], 58, 12)
    song.melody(CLARINET, 48, second, 76, 0, 0.85)
    song.melody(PIZZ, 48, second, 66, 12, 0.5)
    song.melody(BOX, 72, second, 82, 12, 0.8)
    song.melody(FLUTE, 72, second, 60, 0, 0.8)
    return song, True, -19


def moving():
    """Moving Box Harbor: a stomping sea shanty with whistle, accordion and tuba."""
    song = Song(132, 96, key=0, seed=8)
    verse = [(69, 1), (69, .5), (69, .5), (69, 1), (69, .5), (69, .5), (69, 1), (62, 1), (65, 1), (69, 1),
             (67, 1), (67, .5), (67, .5), (67, 1), (67, .5), (67, .5), (67, 1), (60, 1), (64, 1), (67, 1),
             (69, 1), (69, .5), (69, .5), (69, 1), (69, .5), (71, .5), (72, 1), (74, 1), (72, 1), (69, 1),
             (67, 1), (65, .5), (64, .5), (62, 1), (60, 1), (62, 2), (62, 1), (None, 1)]
    answer = [(74, 1.5), (72, .5), (69, 1), (72, 1), (74, 1), (69, 1), (65, 2), (72, 1.5), (71, .5), (67, 1), (71, 1), (72, 1), (67, 1), (64, 2),
              (65, 1), (67, 1), (69, 1), (72, 1), (74, .5), (76, .5), (74, .5), (72, .5), (69, 2), (67, .5), (69, .5), (67, .5), (65, .5), (64, 1), (60, 1), (62, 3), (None, 1)]
    low = ["Dm", "Dm", "C", "C", "Dm", "F", "C", "Dm"]
    high = ["Dm", "Dm", "C", "C", "F", "Dm", "C", "Dm"]
    for part, names in enumerate([low, low, high]):
        start = part * 32
        bass(song, TUBA, start, names, 4, [(0, 0, .7), (1, 7, .5), (2, 0, .7), (3, 7, .5)], 80)
        comp(song, ACCORDION, start, names, 4, [(1, .3), (3, .3)], 46)
        comp(song, STEEL, start, names, 4, [(.5, .3), (1.5, .3), (2.5, .3), (3.5, .3)], 40)
        song.rhythm(KICK, start, start + 32, 2, [(0, 84)])
        song.rhythm(CLAP, start, start + 32, 2, [(1, 58)])
        song.rhythm(LOW_BLOCK, start, start + 32, 4, [(1.5, 48), (3.5, 48)])
        song.rhythm(TAMBOURINE, start, start + 32, 1, [(0, 26), (.5, 38)])
    song.melody(ACCORDION, 0, verse, 80, 0, 0.85)
    song.melody(WHISTLE, 32, verse, 70, 12, 0.85)
    song.melody(NYLON, 32, verse, 72, 0, 0.7)
    song.melody(ACCORDION, 64, answer, 82, 0, 0.9)
    song.melody(WHISTLE, 64, answer, 60, 12, 0.85)
    song.note(DRUMS, 0, CRASH, 1, 48)
    return song, True, -19


def garden():
    """Garden Crate: a barefoot jig in six-eight with flute, plucked strings and a bassoon that digs."""
    song = Song(176, 96, key=7, seed=12)
    third = 0.5
    first = [(64, third), (67, third), (72, third), (71, third), (69, third), (67, third), (69, 1), (72, third), (67, 1.5),
             (65, third), (69, third), (72, third), (74, third), (72, third), (69, third), (71, 1), (67, third), (62, 1.5),
             (64, third), (67, third), (72, third), (76, third), (74, third), (72, third), (69, 1), (72, third), (77, 1.5),
             (76, third), (74, third), (72, third), (71, third), (69, third), (71, third), (72, 1.5), (None, 1.5)]
    second = [(76, 1), (74, third), (72, 1), (69, third), (72, third), (71, third), (69, third), (65, 1.5),
              (67, 1), (69, third), (71, 1), (74, third), (72, third), (71, third), (72, third), (67, 1.5),
              (69, 1), (72, third), (77, 1), (76, third), (74, third), (72, third), (69, third), (72, 1.5),
              (74, third), (72, third), (71, third), (69, third), (67, third), (71, third), (72, 1.5), (None, 1.5)]
    low = ["C", "C", "Dm", "G", "C", "F", "G7", "C"]
    high = ["Am", "F", "G", "C", "F", "Dm", "G7", "C"]
    for part, names in enumerate([low, low, high, high]):
        start = part * 24
        bass(song, BASS, start, names, 3, [(0, 0, 1), (1.5, 7, 0.8)], 72)
        bass(song, PIZZ, start, names, 3, [(0, 12, 0.4), (1.5, 19, 0.4)], 74)
        comp(song, NYLON, start, names, 3, [(0.5, 0.25), (1, 0.25), (2, 0.25), (2.5, 0.25)], 48)
        song.rhythm(SHAKER, start, start + 24, 1.5, [(0, 40), (0.5, 24), (1, 30)])
        song.rhythm(LOW_BLOCK, start, start + 24, 3, [(0, 46), (1.5, 40)])
        song.rhythm(HIGH_BLOCK, start, start + 24, 3, [(1, 40), (2.5, 46)])
        song.rhythm(KICK, start, start + 24, 3, [(0, 62)])
        song.rhythm(CLAP, start, start + 24, 3, [(1.5, 40)])
    song.melody(FLUTE, 0, first, 78, 12, 0.85)
    song.melody(BASSOON, 24, first, 76, -12, 0.7)
    song.melody(GLOCK, 24, [(None, 10.5), (74, 0.5), (79, 1), (None, 9), (79, 0.5), (76, 0.5), (72, 1), (None, 1)], 48, 12, 0.8)
    song.melody(CLARINET, 48, second, 78, 0, 0.85)
    song.melody(MARIMBA, 48, second, 56, 12, 0.5)
    song.melody(FLUTE, 72, second, 78, 12, 0.85)
    song.melody(NYLON, 72, second, 70, 0, 0.7)
    song.note(DRUMS, 0, TRIANGLE, 1, 44)
    return song, True, -19


def town():
    """People town: a sunny stroll with steel guitar, whistle and glockenspiel. No hurry, nothing falls here."""
    song = Song(104, 64, key=5, seed=9)
    order = [CHORDS_A, CHORDS_B, ["F", "C", "Dm", "G"], CHORDS_B]
    for part, chords in enumerate(order):
        start = part * 16
        bass(song, BASS, start, chords, 4, [(0, 0, 1.4), (2, 7, .9), (3.5, 0, .4)], 66)
        comp(song, STEEL, start, chords, 4, [(.5, .3), (1.5, .3), (2.5, .3), (3.5, .3)], 44)
        bass(song, NYLON, start, chords, 4, [(0, 12, .8), (1, 16 if chords[0] != "Am" else 15, .8), (2, 19, .8), (3, 24, .8)], 58)
        song.rhythm(SHAKER, start, start + 16, 1, [(0, 34), (.5, 26), (.75, 16)])
        song.rhythm(STICK, start, start + 16, 4, [(1, 40), (3, 44)])
        song.rhythm(TRIANGLE, start, start + 16, 8, [(0, 36)])
    song.melody(WHISTLE, 0, THEME_A, 64, 12, 0.85)
    song.melody(GLOCK, 16, THEME_B, 60, 12, 0.8)
    song.melody(CLARINET, 16, THEME_B, 54, 0, 0.8)
    song.melody(FLUTE, 32, [(72, 1), (69, .5), (72, .5), (77, 1.5), (76, .5), (76, 1), (72, 1), (67, 2), (69, 1), (65, .5), (69, .5), (74, 1.5), (72, .5), (71, 1), (74, 1), (79, 2)], 68, 0, 0.9)
    song.melody(WHISTLE, 48, THEME_B, 62, 12, 0.85)
    song.melody(BOX, 48, THEME_B, 50, 24)
    return song, True, -20


def lala():
    """Lala's song for the town: the theme as a small dance with accordion, clarinet and claps."""
    song = Song(128, 64, key=3, seed=10)
    for part, chords in enumerate([CHORDS_A, CHORDS_B, ["F", "G", "Em", "Am"], ["F", "G", "C", "C"]]):
        start = part * 16
        bass(song, TUBA, start, chords, 4, [(0, 0, .7), (2, 7, .7)], 74)
        comp(song, ACCORDION, start, chords, 4, [(1, .35), (3, .35)], 44)
        comp(song, STEEL, start, chords, 4, [(1, .3), (1.5, .2), (3, .3), (3.5, .2)], 40)
        song.rhythm(KICK, start, start + 16, 2, [(0, 68)])
        song.rhythm(CLAP, start, start + 16, 2, [(1, 48)])
        song.rhythm(TAMBOURINE, start, start + 16, 1, [(0, 26), (.5, 38)])
    chorus = [(77, 1), (76, .5), (74, .5), (72, 1), (69, 1), (74, 1), (72, .5), (71, .5), (67, 2), (76, 1), (74, .5), (72, .5), (71, 1), (67, 1), (69, 3), (None, 1),
              (77, 1), (76, .5), (77, .5), (81, 1), (77, 1), (79, 1), (77, .5), (74, .5), (71, 2), (72, 1), (76, 1), (79, 1), (76, 1), (84, 2), (None, 2)]
    song.melody(CLARINET, 0, THEME_A, 80, 0, 0.8)
    song.melody(ACCORDION, 16, THEME_B, 76, 0, 0.9)
    song.melody(XYLO, 16, THEME_B, 56, 12, 0.5)
    song.melody(ACCORDION, 32, chorus, 80, 0, 0.9)
    song.melody(WHISTLE, 32, chorus, 56, 0, 0.85)
    return song, True, -19


def win():
    song = Song(150, 7, key=2, seed=5)
    song.melody(XYLO, 0, [(67, 1 / 3), (72, 1 / 3), (76, 1 / 3), (79, 2 / 3), (76, 1 / 3), (79, 1), (84, 2)], 92, 0)
    song.melody(CLARINET, 1, [(64, .67), (60, .33), (64, 1), (67, 2)], 74, 0)
    for time, name in ((1, "C"), (2, "G"), (3, "C")):
        for pitch in CHORDS[name][1]:
            song.note(PIZZ, time, pitch, .5, 82)
    song.note(BASS, 3, 36, 2, 84)
    song.note(DRUMS, 3, CRASH, 1, 66)
    song.note(DRUMS, 3, TRIANGLE, 1, 70)
    return song, False, -16


def lose():
    song = Song(104, 6, key=2, seed=6)
    song.melody(BASSOON, 0, [(67, .5), (66, .5), (65, .5), (64, 1.5)], 88, -12)
    song.melody(PIZZ, 0, [(60, .5), (59, .5), (58, .5), (57, 1)], 84, 0)
    song.note(TUBA, 3, 36, 1.4, 86)
    song.note(DRUMS, 3, LOW_BLOCK, 1, 80)
    return song, False, -17


PIECES = {"music_menu": menu, "music_shoebox": shoebox, "music_pizza": pizza, "music_sewing": sewing, "music_moving": moving, "music_garden": garden, "music_town": town, "music_lala": lala,
          "win": win, "lose": lose}
for piece in sys.argv[2:] or PIECES:
    render(piece, *PIECES[piece]())
