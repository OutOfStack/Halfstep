"""Package Unity's ad hoc signed Apple silicon player without modifying the bundle."""

import plistlib
import shutil
import sys
import zipfile
from pathlib import Path


def package(app):
    contents = app / "Contents"
    plist = contents / "Info.plist"
    info = plistlib.loads(plist.read_bytes())
    main = contents / "MacOS" / info["CFBundleExecutable"]
    if main.parent != contents / "MacOS" or not (contents / "_CodeSignature/CodeResources").is_file():
        raise ValueError("Expected a signed macOS app bundle.")
    if info.get("CFBundleIdentifier") != "com.outofstack.halfstep" or not info.get("NSLocalNetworkUsageDescription"):
        raise ValueError("Missing Halfstep bundle ID or local network permission message.")
    with main.open("rb") as binary:
        # Little-endian Mach-O 64-bit magic followed by CPU_TYPE_ARM64.
        if binary.read(8) != bytes.fromhex("cffaedfe 0c000001"):
            raise ValueError("Expected the Unity 7 Apple silicon player.")

    output = app.with_suffix(".zip")
    with zipfile.ZipFile(output, "w") as archive:
        root = Path(__file__).resolve().parents[1]
        archive.write(root / "LICENSE", "LICENSE.txt")
        archive.write(root / "Assets/Loadout/Oswald-Bold - OFL.txt", "Oswald-Bold - OFL.txt")
        for path in sorted(contents.rglob("*")):
            if not path.is_file():
                continue
            entry = zipfile.ZipInfo.from_file(path, path.relative_to(app.parent).as_posix())
            entry.create_system = 3  # Store Unix permissions even when building on Windows.
            executable = path.parent == main.parent or path.suffix in (".dylib", ".bundle")
            entry.external_attr = (0o100755 if executable else 0o100644) << 16
            entry.compress_type = zipfile.ZIP_DEFLATED
            with path.open("rb") as source, archive.open(entry, "w") as dest:
                shutil.copyfileobj(source, dest)

    with zipfile.ZipFile(output) as archive:
        binary = archive.getinfo(main.relative_to(app.parent).as_posix())
        if binary.create_system != 3 or not (binary.external_attr >> 16 & 0o111):
            raise ValueError("The archived player lost its executable permissions.")
        if archive.read(plist.relative_to(app.parent).as_posix()) != plist.read_bytes():
            raise ValueError("The archived app metadata changed after signing.")
    print(f"Packaged {output} for Apple silicon")


if __name__ == "__main__":
    package(Path(sys.argv[1]))
