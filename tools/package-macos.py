"""Package Unity's Windows-built macOS player for a private Apple silicon test."""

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
    if main.parent != contents / "MacOS" or (contents / "_CodeSignature").exists():
        raise ValueError("Expected Unity's unsigned Windows build.")
    with main.open("rb") as binary:
        # Little-endian Mach-O 64-bit magic followed by CPU_TYPE_ARM64.
        if binary.read(8) != bytes.fromhex("cffaedfe 0c000001"):
            raise ValueError("Expected the Unity 7 Apple silicon player.")

    info["CFBundleIdentifier"] = "com.outofstack.halfstep"
    info["NSLocalNetworkUsageDescription"] = (
        "Halfstep finds and connects to another player on your network for a private High Noon duel."
    )
    output = app.with_suffix(".zip")
    with zipfile.ZipFile(output, "w") as archive:
        for path in sorted(contents.rglob("*")):
            if not path.is_file():
                continue
            entry = zipfile.ZipInfo.from_file(path, path.relative_to(app.parent).as_posix())
            entry.create_system = 3  # Store Unix permissions even when building on Windows.
            executable = path.parent == main.parent or path.suffix == ".dylib"
            entry.external_attr = (0o100755 if executable else 0o100644) << 16
            entry.compress_type = zipfile.ZIP_DEFLATED
            if path == plist:
                archive.writestr(entry, plistlib.dumps(info))
            else:
                with path.open("rb") as source, archive.open(entry, "w") as dest:
                    shutil.copyfileobj(source, dest)

    with zipfile.ZipFile(output) as archive:
        binary = archive.getinfo(main.relative_to(app.parent).as_posix())
        if binary.create_system != 3 or not (binary.external_attr >> 16 & 0o111):
            raise ValueError("The archived player lost its executable permissions.")
        if plistlib.loads(archive.read(plist.relative_to(app.parent).as_posix())) != info:
            raise ValueError("The archived app metadata is incomplete.")
    print(f"Packaged {output} for Apple silicon")


if __name__ == "__main__":
    package(Path(sys.argv[1]))
