import unittest
from unittest.mock import patch
try:
    from visual import review
    from PIL import Image
except ModuleNotFoundError as e:
    if e.name != "PIL":
        raise
    review = None


@unittest.skipUnless(review, "optional Pillow")
class Visual(unittest.TestCase):
    def test_motion(self):
        class Movie:
            width, height, n_frames = 4, 2, 4
            info = {"duration": 50}
            def seek(self, i):
                self.i = i
            def convert(self, mode):
                frame = Image.new(mode, (4, 2))
                if self.i >= 2:
                    frame.paste("white", (2, 0, 4, 2))
                return frame
            def __enter__(self):
                return self
            def __exit__(self, *args):
                pass
        with patch("visual.Image.open", return_value=Movie()):
            row = review("sample", 1)["relative"]
            self.assertEqual(row["window"], [1, 3])
            self.assertEqual(row["ms"], 100)
            self.assertEqual(row["extra"], 20)
