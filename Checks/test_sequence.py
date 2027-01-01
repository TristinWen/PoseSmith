import math
import unittest
from sequence import compare


def rig(fps):
    # Analytic point rig with fixed world support during the two cuts.
    for i in range(7*fps+1):
        t = i/fps
        p = min(6, int(t))
        x = min(t, 1) + max(0, t-6)
        swing = math.sin(2*math.pi*t) if p in (0, 6) else 0
        reach = (0, 0, t-2, 1, 1, 6-t, 0)[p]
        yield (i, t, p, p in (0, 6) and i % (fps//2) == 0, 3 if 2 <= p <= 5 else 0,
               x, 0, 0, x, 1+.05*abs(swing), 0, x+reach, 1, swing+reach*math.cos(math.pi*t),
               x+swing, max(0, swing), -.1, x-swing, max(0, -swing), .1)


class Playback(unittest.TestCase):
    def test_replay(self):
        for fps in (30, 60, 120):
            steps, plants = compare(rig(fps), rig(fps), fps)
            self.assertEqual(plants, [(j, 2*fps, 6*fps) for j in range(2)])
            self.assertEqual(steps, [0, fps//2, 6*fps, 13*fps//2, 7*fps])

    def test_bad_takes(self):
        a = list(rig(30))
        for col, value in [(1, 0), (2, 3), (3, True), (4, 1), (7, math.nan)]:
            b = a.copy()
            b[30] = (*a[30][:col], value, *a[30][col+1:])
            with self.assertRaisesRegex(ValueError, "30"):
                compare(a, b, 30, edited=True)
        b = [r[:2]+(4,)+r[3:] if r[2] == 3 else r for r in a]
        with self.assertRaisesRegex(ValueError, "90"):
            compare(b, b, 30)
        with self.assertRaises(ValueError):
            compare(a[:180], a[:180], 30)
        with self.assertRaisesRegex(ValueError, "210"):
            compare(a, a[:-1], 30)
        b = a.copy()
        b[8] = (*a[8][:-1], 2)
        with self.assertRaisesRegex(ValueError, "at 8"):
            compare(a, b, 30)
        compare(a, b, 30, edited=True)

    def test_peaks_and_boundaries(self):
        from sequence import metrics
        a = list(rig(30))
        a[90] = (*a[90][:14], a[90][14]+.02, *a[90][15:])
        peaks = metrics(a, 30, 3, 4)
        self.assertAlmostEqual(peaks["sole0_m"][0], .02)
        self.assertEqual(peaks["sole0_m"][1], 90)
        self.assertEqual(peaks["sole1_m"][0], 0)
        self.assertEqual(peaks["root_mps"][0], 0)
        self.assertEqual(peaks["pelvis_mps2"][0], 0)
        self.assertGreater(peaks["wrist_relative_mps"][0], 3)
        self.assertNotIn("sole0_m", metrics(a, 30, 0, 1))

    def test_stride_peaks(self):
        from sequence import stride_peaks
        for fps in (30, 60, 120):
            trace = [(0, -.001, .3), (5/fps**2, .04, .2), (0, .3, 0)]
            peaks = stride_peaks(iter(trace), fps)
            self.assertAlmostEqual(peaks["vertical_mps2"][0], 10)
            self.assertEqual(peaks["vertical_mps2"][1], 1)
            self.assertEqual(peaks["flight_m"], (.04, 1))
            for invalid in (trace[:2], trace+[(0, math.nan, 0)]):
                with self.assertRaises(ValueError):
                    stride_peaks(invalid, fps)
