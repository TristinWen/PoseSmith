import unittest
from test_reviews import sample
from workbench import render


class Player(unittest.TestCase):
    def test_private_fields_and_escaping(self):
        row = sample(0)
        row["clip"] = "</script><b>"
        data = dict(ticket="never-export", motionCheck=row)
        html = render(data, data)
        self.assertNotIn("never-export", html)
        self.assertNotIn("</script><b>", html)
        self.assertEqual(html.count("data:image/png;base64,"), 2)
        with self.assertRaises(ValueError):
            render(data, dict(motionCheck=sample(1)))
