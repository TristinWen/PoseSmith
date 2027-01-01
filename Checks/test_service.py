import unittest
from unittest.mock import Mock
from service import preview


class Guard(unittest.TestCase):
    def test_unavailable(self):
        for state in ["DIRTY","BUSY","unknown"]:
            execute = Mock()
            execute.return_value.stdout = state
            with self.assertRaises(RuntimeError):
                preview(".", {"walk":{}}, "walk", execute)
            execute.assert_called_once()
