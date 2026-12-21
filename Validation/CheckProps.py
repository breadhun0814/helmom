"""Check offline player assets and the packed Unity texture streams."""
from pathlib import Path
import struct, io, hashlib
from PIL import Image
from collections import Counter
root=Path(__file__).resolve().parents[1]
assets=root/'Assets/StreamingAssets'
player=root.parent/'Helmom-Play/Sightline_Data/StreamingAssets'
count=Counter()
def digest(p):
    return hashlib.sha256(p.read_bytes()).digest()
def read(f,n):
    data=f.read(n)
    if len(data)!=n: raise ValueError(f.name)
    return data
for src in assets.rglob('*'):
    if not src.is_file() or src.name.endswith('.meta'): continue
    target=player/src.relative_to(assets)
    if digest(src)!=digest(target): raise ValueError(src)
    count['identical']+=1
    if src.parent.name!='Props':continue
    with src.open('rb') as f:
        v,n=struct.unpack('<II',read(f,8))
        assert v<=65535 and n%3==0
        read(f,32*v)
        assert max(struct.unpack('<%dI'%n,read(f,4*n)))<v
        layers=0
        while f.tell()<src.stat().st_size:
            data=read(f,struct.unpack('<I',read(f,4))[0])
            with Image.open(io.BytesIO(data)) as pic:
                if layers: assert max(pic.size)<=512
                pic.verify()
            layers+=1
        assert layers in (1,3)
        count['props']+=1
        if layers==3:count['PBR']+=1
print(dict(count))