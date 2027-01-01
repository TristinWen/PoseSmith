import unittest
from audit import inspect_take


class Audit(unittest.TestCase):
    def test_peaks(self):
        limits = dict(slip=.01, grip=.01, reversal=0, jerk=20, repeat=.001)
        take = [dict(tick=i, pose=[i, 0], slip=0, grip=0, reversal=0, jerk=0) for i in range(4)]
        self.assertTrue(inspect_take(take, limits, take)["passed"])
        edited = [dict(r, grip=i*.02, pose=[i, i*.01]) for i, r in enumerate(take)]
        result = inspect_take(edited, limits, take)
        self.assertFalse(result["passed"])
        self.assertEqual(result["channels"]["repeat"]["first"], 1)
        self.assertEqual(result["channels"]["grip"]["tick"], 3)
        for bad in [[], take[1:], [dict(take[0], grip=float("nan"))], [dict(tick=0)]]:
            with self.assertRaises(ValueError):
                inspect_take(bad, dict(grip=.01))
