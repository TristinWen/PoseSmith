"""Select windows from paired, fixed-camera GIFs. Optional Pillow dependency."""
import json
from PIL import Image, ImageChops, ImageStat


def review(path, radius=2):
    if type(radius) is not int or radius < 0:
        raise ValueError("invalid radius")
    rows = []
    previous = None
    elapsed = 0
    with Image.open(path) as movie:
        if movie.width % 2 or getattr(movie, "n_frames", 1) < 3:
            raise ValueError("expected paired animation")
        half = movie.width // 2
        for i in range(movie.n_frames):
            movie.seek(i)
            frame = movie.convert("RGB")
            pair = [frame.crop((x, 0, x+half, movie.height)) for x in (0, half)]
            row = {"tick": i, "ms": elapsed, "difference": delta(*pair)}
            if previous:
                for name, last, now in zip(("before", "after"), previous, pair):
                    row[name] = delta(last, now)*1000/duration
                row["extra"] = row["after"]-row["before"]
            duration = movie.info.get("duration", 0)
            if duration <= 0:
                raise ValueError("missing frame duration")
            rows.append(row)
            elapsed += duration
            previous = pair

    def peak(name, candidates):
        hit = max(candidates, key=lambda r: r[name])
        i = hit["tick"]
        return dict(hit, window=[max(0, i-radius), min(len(rows)-1, i+radius)])

    return dict(frames=len(rows), duration_ms=elapsed,
                change=peak("difference", rows), motion=peak("after", rows[1:]),
                relative=peak("extra", rows[1:]))


def delta(a, b):
    return sum(ImageStat.Stat(ImageChops.difference(a, b)).mean)/(3*255)


if __name__ == "__main__":
    import sys
    print(json.dumps([review(path) for path in sys.argv[1:]], indent=2))
