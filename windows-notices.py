from pathlib import Path
import importlib.metadata as meta
import shutil, sys
out = Path("dist/Engine")
for f in ("LICENSE", "WINDOWS-PREVIEW.txt"):
    shutil.copy(f, out)
docs = out / "Notices"
docs.mkdir(exist_ok=True)
shutil.copy(Path(sys.base_prefix)/"LICENSE.txt", docs/"Python.txt")
packages = []
for d in meta.distributions():
    name = d.metadata["Name"]
    if name.lower() != "freefall":
        packages.append(f"{name}=={d.version}")
    for f in d.files or []:
        if f.name.lower().startswith(("license", "copying", "notice", "authors")) and ".." not in f.parts and Path(d.locate_file(f)).is_file():
            shutil.copy(d.locate_file(f), docs/(name+"-"+"-".join(f.parts)))
Path("windows-build.txt").write_text("\n".join(sorted(set(packages)))+"\n")
shutil.copy("windows-build.txt", docs)
