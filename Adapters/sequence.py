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


def metrics(rows, fps, start, stop):
    """Measure [start, stop) seconds. Use full take history for boundary differences."""
    from math import dist

    data = list(rows)
    compare(data, data, fps)
    peaks = {}
    anchors = [None, None]
    previous_velocity = None
    for i, row in enumerate(data):
        active = start <= row[1] < stop

        def record(key, value):
            if active and (key not in peaks or value > peaks[key][0]):
                peaks[key] = value, i

        for j in range(2):
            sole = row[14+3*j:17+3*j]
            if not row[4] & (1 << j):
                anchors[j] = None
            elif anchors[j] is None:
                anchors[j] = sole
            else:
                record(f"sole{j}_m", dist(anchors[j], sole))
        if i:
            prev = data[i-1]
            record("root_mps", fps*dist(row[5:8], prev[5:8]))
            velocity = tuple(fps*(row[k]-prev[k]) for k in range(8, 11))
            if previous_velocity is not None and start <= prev[1] < stop:
                value = fps*dist(velocity, previous_velocity)
                key = "pelvis_mps2"
                if key not in peaks or value > peaks[key][0]:
                    peaks[key] = value, i-1
            previous_velocity = velocity
            wrist = tuple(row[k]-row[k-6] for k in range(11, 14))
            last = tuple(prev[k]-prev[k-6] for k in range(11, 14))
            record("wrist_relative_mps", fps*dist(wrist, last))
    return peaks

def stride_peaks(samples, fps):
    """Consecutive (pelvis height, left clearance, right clearance) in metres."""
    if not isfinite(fps) or fps <= 0:
        raise ValueError("invalid frequency")
    heights = []
    acceleration = flight = None
    for tick, (y, left, right) in enumerate(samples):
        if not all(map(isfinite, (y, left, right))):
            raise ValueError(f"invalid sample at {tick}")
        gap = max(0, min(left, right))
        if flight is None or gap > flight[0]:
            flight = gap, tick
        if len(heights) == 2:
            a = abs(y - 2*heights[1] + heights[0]) * fps**2
            if acceleration is None or a > acceleration[0]:
                acceleration = a, tick-1
            heights.pop(0)
        heights.append(y)
    if acceleration is None:
        raise ValueError("need at least three samples")
    return {"vertical_mps2": acceleration, "flight_m": flight}
