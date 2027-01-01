import unittest
from revision import Revision


class Edits(unittest.TestCase):
    def test_transaction(self):
        r = Revision(dict(a=1,b=0), ["b"])
        for bad in [dict(a=.5,b=1),dict(a=float("nan")),dict(c=0)]:
            with self.assertRaises(ValueError):
                r.edit(0,"patch",bad)
        self.assertEqual(r.snapshot()["values"]["a"],1)
        r.edit(0,"patch",dict(a=.4))
        with self.assertRaises(ValueError):
            r.edit(0,"accept")
        r.edit(1,"accept")
        r.edit(2,"patch",dict(a=.2))
        self.assertEqual(r.edit(3,"rollback")["values"]["a"],.4)
