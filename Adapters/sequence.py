"""Offline comparison of fixed-tick animation captures. No engine dependency."""
import csv
from math import isfinite
from itertools import zip_longest

PHASES = ("run", "brake", "draw", "sweep", "reverse", "sheathe", "resume")


def read(stream):
    for i, row in enumerate(csv.reader(stream)):
        if len(row) < 20 or row[3] not in ("True", "False"):
            raise ValueError(f"invalid capture at {i}")
        yield (int(row[0]), float(row[1]), int(row[2]), row[3] == "True",
               int(row[4]), *map(float, row[5:]))


def compare(first, second, fps, *, edited=False):
    """Require identical clocks and events even when pose changes are intentional."""
    if fps <= 0 or not isfinite(fps):
        raise ValueError("invalid rate")
    phase = -1
    steps, intervals = [], []
    starts = [None, None]
    width = None
    for i, (a, b) in enumerate(zip_longest(first, second)):
        if a is None or b is None:
            raise ValueError(f"missing sample {i}")
        if width is None:
            width = len(a)
        if a[:5] != b[:5] or (not edited and a != b):
            raise ValueError(f"divergence at {i}")
        tick, t, p, step, mask = a[:5]
        if (tick != i or abs(t-i/fps) > 1e-5 or mask not in range(4)
                or p not in (phase, phase+1) or p not in range(len(PHASES))
                or width < 20 or len(a) != width or len(b) != width
                or not all(map(isfinite, a+b))):
            raise ValueError(f"invalid sequence at {i}")
        phase = p
        if step:
            steps.append(tick)
        for foot in range(2):
            if mask & (1 << foot):
                if starts[foot] is None:
                    starts[foot] = tick
            elif starts[foot] is not None:
                intervals.append((foot, starts[foot], tick))
                starts[foot] = None
    if phase != len(PHASES)-1:
        raise ValueError("incomplete sequence")
    intervals.extend((j, start, i+1) for j, start in enumerate(starts) if start is not None)
    return steps, intervals
