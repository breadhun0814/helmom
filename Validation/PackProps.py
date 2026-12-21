"""Import single-mesh GLB props from Mint's CC0 collection. PC binary layout shared with FamilySedan."""
from pathlib import Path
import numpy as np,json,struct,io
from PIL import Image
dest=Path("Assets/StreamingAssets/Props")
dest.mkdir(exist_ok=True)
for file in sorted(Path("../OpenProps").glob("*.glb")):
    data=file.read_bytes()
    if data[:4]!=b"glTF":continue
    sz=struct.unpack_from("<I",data,12)[0]
    doc=json.loads(data[20:20+sz])
    def view(index):
        b=doc["bufferViews"][index]
        start=28+sz+b.get("byteOffset",0)
        return data[start:start+b["byteLength"]]
    def attr(idx,columns=3):
        a=doc["accessors"][idx]
        return np.frombuffer(view(a["bufferView"]),{5126:"<f4",5123:"<u2",5125:"<u4"}[a["componentType"]],offset=a.get("byteOffset",0)).reshape(-1,columns).copy()
    if len(doc["meshes"])!=1 or len(doc["meshes"][0]["primitives"])!=1:
        print("Skipped multi-material",file.stem);continue
    p=doc["meshes"][0]["primitives"][0]
    v,n,uv=[attr(p["attributes"][typ],size) for typ,size in (("POSITION",3),("NORMAL",3),("TEXCOORD_0",2))]
    v[:,1]-=v[:,1].min()
    v[:,0]*=-1;n[:,0]*=-1;uv[:,1]=1-uv[:,1]
    ix=attr(p["indices"])[:,::-1].astype("<i4")
    assert len(v)<65535
    tex=doc["materials"][p.get("material",0)]["pbrMetallicRoughness"]["baseColorTexture"]["index"]
    img=view(doc["images"][doc["textures"][tex]["source"]]["bufferView"])
    with (dest/(file.stem+".bytes")).open("wb") as out:
        out.write(struct.pack("<II",len(v),ix.size));out.write(np.column_stack((v,n,uv)).astype("<f4").tobytes());out.write(ix.tobytes())
        out.write(struct.pack("<I",len(img)));out.write(img)
        mat=doc["materials"][p.get("material",0)]
        orm=mat["pbrMetallicRoughness"].get("metallicRoughnessTexture")
        normal=mat.get("normalTexture")
        if orm and normal:
            # Append glTF data textures in linear space. Keep only one shared pair per asset.
            size=512 if np.max(np.ptp(v,axis=0))>1 or file.stem.startswith("white") else 256
            for field in (orm,normal):
                src=doc["images"][doc["textures"][field["index"]]["source"]]
                raw=view(src["bufferView"])
                with Image.open(io.BytesIO(raw)) as image:
                    image=image.convert("RGB")
                    image.thumbnail((size,size),Image.Resampling.LANCZOS)
                    buf=io.BytesIO()
                    image.save(buf,format="PNG")
                out.write(struct.pack("<I",buf.tell()))
                out.write(buf.getvalue())
    print(file.stem,len(ix),np.round(np.ptp(v,axis=0)/np.ptp(v[:,1]),2))