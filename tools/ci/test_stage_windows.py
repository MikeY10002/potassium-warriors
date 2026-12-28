"""Run with python -m unittest discover -s tools/ci."""
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from stage_windows import REQUIRED, stage


class WindowsPackageTests(unittest.TestCase):
    def setUp(self):
        scratch = TemporaryDirectory()
        self.addCleanup(scratch.cleanup)
        self.root = Path(scratch.name)
        self.output = self.root / "out"
        self.player = self.root / "Builds/Windows"
        for name in REQUIRED:
            file = self.player / name
            file.parent.mkdir(parents=True, exist_ok=True)
            file.write_bytes(b"MZtest")
        (self.player / "steam_appid.txt").write_text("1949740\n")
        (self.root / "LICENSE.md").write_text("License")
        (self.root / "docs").mkdir()
        (self.root / "docs/soundtrack.txt").write_text("Music guide")

    def package(self):
        stage(self.root, "Builds/Windows", self.output, "a" * 40)

    def test_layout_and_exclusions(self):
        for path in ("demos/local.dem", "Music/BananaMenu.mp3", "unrelated.txt", "BananaShooter2_Data/maps/test.map",
                     "BananaShooter2_Data/Managed/test.pdb", "BananaShooter2_Data/SteamWorkshopTemp/item"):
            file = self.player / path
            file.parent.mkdir(parents=True, exist_ok=True)
            file.write_text("excluded")
        self.package()
        files = {f.relative_to(self.output).as_posix() for f in self.output.rglob("*") if f.is_file()}
        self.assertEqual(files, set(REQUIRED) | {"LICENSE.md", "READ ME.txt", "Music/README.txt"})
        self.assertIn("a" * 40, (self.output / "READ ME.txt").read_text())

    def test_release_instructions(self):
        stage(self.root, "Builds/Windows", self.output, "a" * 40, release=True)
        instructions = (self.output / "READ ME.txt").read_text()
        self.assertIn("Potassium Warriors V2.1 | Merge 1 experimental Windows x64", instructions)
        self.assertIn("Run BananaShooter2.exe", instructions)
        self.assertNotIn("GitHub Actions", instructions)

    def test_missing_file(self):
        (self.player / "UnityPlayer.dll").unlink()
        with self.assertRaisesRegex(ValueError, "Missing player file"):
            self.package()

    def test_lfs_pointer_in_place_of_plugin(self):
        (self.player / REQUIRED[5]).write_text("version https://git-lfs.github.com/spec/v1")
        with self.assertRaisesRegex(ValueError, "Invalid Windows binary"):
            self.package()

    def test_wrong_app_id(self):
        (self.player / "steam_appid.txt").write_text("0")
        with self.assertRaisesRegex(ValueError, "Steam App ID"):
            self.package()
