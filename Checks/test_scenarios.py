import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from subprocess import CompletedProcess
from scenarios import run


class Runner(unittest.TestCase):
    def test_suite(self):
        with TemporaryDirectory() as d:
            Path(d, "case.cs").touch()
            suite = {"case": dict(script="case.cs", expect="PASSED")}
            def invoke(*a, **kw):
                return CompletedProcess(a, 0, "PASSED", "")
            self.assertEqual(run(d, suite, invoke)["case"], "PASSED")
            suite["case"]["expect"] = "missing"
            with self.assertRaises(RuntimeError):
                run(d, suite, invoke)
            suite["case"]["script"] = "../case.cs"
            with self.assertRaises(ValueError):
                run(d, suite, invoke)
