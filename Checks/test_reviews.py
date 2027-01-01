import base64
import unittest
from reviews import compare


def sample(t, suffix=b""):
    data = base64.b64encode(b"\x89PNG\r\n\x1a\n"+suffix).decode()
    return dict(clip="Test", seconds=t, review=dict(mimeType="image/png", imageBase64=data))


class Reviews(unittest.TestCase):
    def test_reordered(self):
        a = dict(ticket="secret", motionCheck=[sample(0), sample(1)])
        b = dict(motionCheck=[sample(1,b"x"), sample(0)])
        result = compare(a,b)
        self.assertEqual([r["changed"] for r in result], [False,True])
        self.assertNotIn("secret", repr(result))
        self.assertIn("imageBase64", a["motionCheck"][0]["review"])

    def test_reject(self):
        for invalid in [[], [sample(0),sample(0)], sample(1), dict(clip="Test",seconds=0)]:
            with self.assertRaises(ValueError):
                compare(dict(motionCheck=sample(0)),dict(motionCheck=invalid))
