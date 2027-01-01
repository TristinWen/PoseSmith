"""Offline per-frame limits for final pose observations."""
from math import isfinite, dist


def inspect_take(frames, limits, repeat=None):
    def valid(x):
        return type(x) in (float, int) and isfinite(x) and x >= 0

    if not limits or not all(map(valid, limits.values())):
        raise ValueError("invalid limits")
    if ("repeat" in limits) != (repeat is not None):
        raise ValueError("repeat needs a reference take and a tolerance")
    if not frames or (repeat is not None and len(repeat) != len(frames)):
        raise ValueError("empty or truncated take")
    results = {k: dict(first=None, peak=-1, tick=None) for k in limits}
    for i, frame in enumerate(frames):
        if frame.get("tick") != i:
            raise ValueError(f"missing tick {i}")
        for name, cap in limits.items():
            if name == "repeat":
                other = repeat[i]
                if other.get("tick") != i or not frame.get("pose") or not other.get("pose"):
                    raise ValueError(f"missing reference at {i}")
                value = dist(frame["pose"], other["pose"])
            else:
                value = frame.get(name)
            if not valid(value):
                raise ValueError(f"bad {name} at {i}")
            r = results[name]
            if value > r["peak"]:
                r.update(peak=value, tick=i)
            if value > cap and r["first"] is None:
                r["first"] = i
    return dict(passed=all(r["first"] is None for r in results.values()), channels=results)
