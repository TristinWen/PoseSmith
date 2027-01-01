"""Pair AssetContinuum motion PNGs locally. Never return edit tickets or write files."""
from hashlib import sha256
from math import isfinite
try:
    from assetcontinuum_sdk import AssetContinuum
except ModuleNotFoundError as exc:
    if exc.name != "assetcontinuum_sdk":
        raise
    from scenereplay_sdk import SceneReplay as AssetContinuum


def frames(response):
    summary, images = AssetContinuum.split_reviews(response)
    checks = summary.get("motionCheck")
    multiple = isinstance(checks, list)
    result = {}
    for i, row in enumerate(checks if multiple else [checks]):
        path = f"motionCheck[{i}].review" if multiple else "motionCheck.review"
        if path not in images:
            raise ValueError("Missing motion PNG")
        clip, t = row.get("clip"), row.get("seconds")
        if not isinstance(clip, str) or not clip or type(t) not in (int, float) or not isfinite(t) or t < 0:
            raise ValueError("Missing motion identity")
        key = (clip, t)
        if key in result:
            raise ValueError("Ambiguous sample")
        result[key] = images[path]
    if not result:
        raise ValueError("Empty motion review")
    return result


def compare(before, after):
    left, right = frames(before), frames(after)
    if left.keys() != right.keys():
        raise ValueError("Different clips or timestamps")
    return [dict(clip=c, seconds=t, before=sha256(left[c,t]).hexdigest(),
                 after=sha256(right[c,t]).hexdigest(), changed=left[c,t] != right[c,t])
            for c, t in sorted(left)]
