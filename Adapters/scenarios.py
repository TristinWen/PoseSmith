"""Run trusted project-local Unity editor scenarios without a player build."""
import json
import subprocess
from pathlib import Path


def run(root, cases, execute=subprocess.run):
    root = Path(root).resolve()
    if not cases:
        raise ValueError("empty suite")
    work = []
    for key, case in cases.items():
        path = (root / case["script"]).resolve()
        marker = case["expect"]
        if not path.is_relative_to(root) or path.suffix != ".cs" or not path.is_file():
            raise ValueError(f"invalid scenario {key}")
        if not isinstance(marker, str) or not marker.strip():
            raise ValueError(f"missing acceptance marker {key}")
        work.append((key, path, marker))
    results = {}
    for key, path, marker in work:
        out = execute(["unity", "command", "script", "eval", "--file", str(path),
                       "--timeout", "150"], cwd=root, capture_output=True, encoding="utf-8", errors="replace", timeout=165)
        if out.returncode or marker not in out.stdout:
            raise RuntimeError(f"{key} failed: {out.stdout[-600:]} {out.stderr[-300:]}")
        results[key] = out.stdout.strip()
    return results


if __name__ == "__main__":
    import argparse
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("manifest", type=Path)
    cli.add_argument("cases", nargs="*")
    args = cli.parse_args()
    suite = json.loads(args.manifest.read_text(encoding="utf-8-sig"))
    print(json.dumps(run(args.manifest.parent, {k: suite[k] for k in args.cases or suite}), indent=2))
