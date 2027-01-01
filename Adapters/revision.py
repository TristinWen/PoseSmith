"""Session-local previews. Accepted snapshots are returned to the owning editor."""
import math


class Revision:
    def __init__(self, values, protected=()):
        self._base = self._validate(values)
        self._live = self._base.copy()
        self._locked = frozenset(protected)
        if self._locked - values.keys():
            raise KeyError("unknown protected channel")
        self.version = 0

    @staticmethod
    def _validate(values):
        if not isinstance(values, dict) or not values or any(
            type(x) not in (int, float) or not math.isfinite(x) or not 0 <= x <= 1
            for x in values.values()
        ):
            raise ValueError("expected normalized weights")
        return values.copy()

    def snapshot(self):
        return dict(version=self.version, values=self._live.copy(), protected=sorted(self._locked))

    def edit(self, version, operation, values=None):
        if type(version) is not int or version != self.version:
            raise ValueError("stale revision")
        if operation == "patch":
            patch = self._validate(values)
            if patch.keys() - self._live.keys() or self._locked.intersection(patch):
                raise ValueError("unknown or protected channel")
            self._live.update(patch)
        elif operation == "protect":
            if not isinstance(values, list) or set(values) - self._live.keys():
                raise ValueError("unknown channel")
            self._locked = self._locked.union(values)
        elif operation == "rollback":
            self._live = self._base.copy()
        elif operation == "accept":
            self._base = self._live.copy()
        else:
            raise ValueError("unknown operation")
        self.version += 1
        return self.snapshot()
