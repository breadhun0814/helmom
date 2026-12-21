"""Package a tested production DLL and player files, without QA or user data."""
from pathlib import Path
from zipfile import ZipFile,ZIP_DEFLATED
root=Path(__file__).resolve().parents[2]/"Helmom-Play"
dll=(root/"Sightline_Data/Managed/Assembly-CSharp.dll").read_bytes()
if any(t in dll for t in (b"LightFilm",b"CityRouteAudit",b"SchoolRouteAudit",b"HuntAudit",b"DoorRun",b"SeatAudit",b"InteriorFilm")):
    raise ValueError("Validation assembly. Build production first.")
files=["Sightline.exe","UnityPlayer.dll","UnityCrashHandler64.exe","Sedan.cmd","읽어주세요.md","AssetSources.md","VisualNotes.md","Interiors-20261221.md"]
dest=root.parent/"Helmom-Windows-20261221.zip"
with ZipFile(dest,"w",compression=ZIP_DEFLATED,compresslevel=2) as z:
    for name in files:
        src=Path(__file__).with_name(name) if name=="Interiors-20261221.md" else root/name
        z.write(src,"Helmom/"+name)
    for name in ("MonoBleedingEdge","D3D12","Sightline_Data"):
        for path in sorted((root/name).rglob("*")):
            if path.is_file() and path.suffix not in {".log",".bak",".pdb",".meta"}:
                z.write(path,"Helmom/"+path.relative_to(root).as_posix())
with ZipFile(dest) as z:
    assert z.testzip() is None and z.read("Helmom/Sightline_Data/Managed/Assembly-CSharp.dll")==dll
    print("Verified",len(z.namelist()),dest.stat().st_size)