"""FIFO JSON lines worker for trusted editor scenarios."""
import json
import subprocess
import sys
from pathlib import Path

import scenarios

STATE = '''if (UnityEditor.EditorApplication.isCompiling ||
 UnityEditor.EditorApplication.isUpdating ||
 UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode) return "BUSY";
for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)
 if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)return "DIRTY";
return "READY";'''


def preview(root, suite, name, execute=subprocess.run):
    case = suite[name]
    status = execute(["unity","command","script","eval","--code",STATE],
                     cwd=root, capture_output=True, text=True, timeout=20, check=True).stdout.strip()
    if status != "READY" and not (status == "DIRTY" and case.get("isolated") is True):
        raise RuntimeError("editor unavailable: " + status)
    return scenarios.run(root, {name: case}, execute)


def serve(dispatch, stream=sys.stdin):
    for line in stream:
        try:
            response = {"result": dispatch(json.loads(line))}
        except subprocess.TimeoutExpired:
            print(json.dumps({"error":"timeout, check editor before restarting worker"}), flush=True)
            return
        except (ValueError, TypeError, AttributeError, KeyError, RuntimeError, OSError, subprocess.SubprocessError) as error:
            response = {"error": str(error)}
        print(json.dumps(response), flush=True)


if __name__ == "__main__":
    path = Path(sys.argv[1]).resolve()
    suite = json.loads(path.read_text(encoding="utf-8-sig"))
    serve(lambda request: preview(path.parent, suite, request["case"]))
