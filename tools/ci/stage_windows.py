"""Stage only Windows player files. GitHub wraps the resulting directory in a ZIP."""
import argparse
from pathlib import Path
import re
import shutil
import zipfile


REQUIRED = (
    "BananaShooter2.exe",
    "UnityPlayer.dll",
    "steam_appid.txt",
    "BananaShooter2_Data/globalgamemanagers",
    "BananaShooter2_Data/Managed/Assembly-CSharp.dll",
    "BananaShooter2_Data/Plugins/x86_64/steam_api64.dll",
    "MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll",
)
OPTIONAL = ("UnityCrashHandler64.exe", "WinPixEventRuntime.dll")
EXCLUDE = {"steamworkshoptemp", "maps", "demos", "logs", "crashes"}
NOTICES = {"license", "license.txt", "license.md", "attribution.txt", "notice", "notice.md"}


def stage(project, build, output, revision, reused=False, release=False):
    if not re.fullmatch("[0-9a-f]{40}", revision):
        raise ValueError("Expected a full commit SHA")
    build = project / build
    output.mkdir(parents=True, exist_ok=False)

    def copy(source, relative):
        if not source.resolve().is_relative_to(project.resolve()) or source.is_symlink():
            raise ValueError(f"Unexpected link: {source}")
        destination = output / relative
        destination.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, destination)

    for name in (*REQUIRED[:3], *OPTIONAL):
        if (build / name).is_file():
            copy(build / name, name)
    for directory in ("BananaShooter2_Data", "MonoBleedingEdge"):
        for source in (build / directory).rglob("*"):
            relative = source.relative_to(build)
            if not source.is_file() or any(part.lower() in EXCLUDE for part in relative.parts):
                continue
            if source.suffix.lower() in {".pdb", ".log", ".dem", ".dmp"}:
                continue
            copy(source, relative)
    for name in REQUIRED:
        file = output / name
        if not file.is_file() or not file.stat().st_size:
            raise ValueError(f"Missing player file: {name}")
        with file.open("rb") as stream:
            header = stream.read(64)
        if name.endswith((".exe", ".dll")) and not header.startswith(b"MZ"):
            raise ValueError(f"Invalid Windows binary: {name}")
    if (output / "steam_appid.txt").read_text(encoding="utf-8-sig").strip() != "1949740":
        raise ValueError("Unexpected Steam App ID")
    copy(project / "LICENSE.md", "LICENSE.md")
    if not reused:
        copy(project / "docs/soundtrack.txt", "Music/README.txt")
    for directory in ("Assets", "Library/PackageCache"):
        for source in (project / directory).rglob("*"):
            name = source.name.lower()
            if source.is_file() and (name in NOTICES or (name.startswith("third") and "notices" in name and name.endswith(".md"))):
                copy(source, Path("Notices") / source.relative_to(project))
    provenance = "Repackaged from an existing Unity player. No fresh Unity build." if reused else "Built by GitHub Actions."
    if release:
        provenance = "Merge 1 experimental Windows x64"
    (output / "READ ME.txt").write_text(
        f"Potassium Warriors V2.1 | {provenance}\nSource revision: {revision}\n\n"
        "Extract the whole ZIP to a new folder. Keep the files together.\n"
        "Open Steam with Banana Shooter in your library. Close the original game.\n"
        "Run BananaShooter2.exe here. Everyone should use the same build.\n"
        "In the launcher, select Merge 1 on all clients for this playtest.\n"
        "This fork uses the original Steam App ID and may share settings and saves.\n"
        "F7 switches killcam views. F8 saves a silent clip.\n"
        "See LICENSE.md and Notices for credits and terms.\n", encoding="utf-8")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("project", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("revision")
    parser.add_argument("--build", default="Builds/Windows")
    kind = parser.add_mutually_exclusive_group()
    kind.add_argument("--reused", action="store_true")
    kind.add_argument("--release", action="store_true")
    parser.add_argument("--zip", type=Path)
    args = parser.parse_args()
    stage(args.project, args.build, args.output, args.revision, args.reused, args.release)
    if args.zip:
        with zipfile.ZipFile(args.zip, "x", zipfile.ZIP_DEFLATED, compresslevel=1) as archive:
            for file in args.output.rglob("*"):
                if file.is_file():
                    archive.write(file, file.relative_to(args.output))
        with zipfile.ZipFile(args.zip) as archive:
            bad = archive.testzip()
            if bad:
                raise ValueError(f"Corrupt ZIP entry: {bad}")
            print(f"Verified {len(archive.namelist())} files in {args.zip}")
