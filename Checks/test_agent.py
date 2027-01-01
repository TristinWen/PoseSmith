import unittest
from agent import session


class Session(unittest.TestCase):
    def test_edit(self):
        call = session(".", {}, {"entries":[dict(key="arm",value=1)]})
        call(dict(method="motion.protect",version=0,values=["arm"]))
        with self.assertRaises(ValueError):
            call(dict(method="motion.patch",version=1,values={"arm":0}))
        self.assertEqual(call(dict(method="motion.describe"))["state"]["version"],1)
        with self.assertRaises(KeyError):
            call(dict(method="motion.preview",case="arbitrary"))
