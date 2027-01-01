"""Local JSON lines API. The caller supplies trusted manifests at launch."""
import json
import sys
from pathlib import Path

from audit import inspect_take
from revision import Revision
from service import preview, serve


def session(root, suite, weights):
    entries = weights["entries"]
    edits = Revision({item["key"]: item["value"] for item in entries})
    if len(entries) != len(edits.snapshot()["values"]):
        raise ValueError("duplicate key")

    def dispatch(request):
        op = request["method"]
        if op == "motion.describe":
            return dict(actions=sorted(suite), channels=entries, state=edits.snapshot())
        if op == "motion.preview":
            return preview(root, suite, request["case"])
        if op == "motion.audit":
            return inspect_take(request["frames"], request["limits"], request.get("repeat"))
        if op == "motion.compare":
            from reviews import compare
            return compare(request["before"], request["after"])
        if op in ("motion.patch","motion.accept","motion.rollback","motion.protect"):
            return edits.edit(request["version"], op.split(".")[1], request.get("values"))
        raise ValueError("unknown method")
    return dispatch


if __name__ == "__main__":
    manifest, catalog = map(Path, sys.argv[1:])
    serve(session(manifest.resolve().parent,
                  json.loads(manifest.read_text(encoding="utf-8-sig")),
                  json.loads(catalog.read_text(encoding="utf-8-sig"))))
