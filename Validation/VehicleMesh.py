"""Pack the CC0 Mint sedan for the offline Player, splitting the driver's door at its actual skin."""
import numpy as np,struct,json,sys,pathlib
data=pathlib.Path(sys.argv[1]).read_bytes()
size=struct.unpack_from('<I',data,12)[0]
doc=json.loads(data[20:20+size])
def buf(i):
    v=doc['bufferViews'][i]
    start=28+size+v.get('byteOffset',0)
    return data[start:start+v['byteLength']]
points=np.frombuffer(buf(0),'<f4').reshape(-1,3).copy()
normal=np.frombuffer(buf(1),'<f4').reshape(-1,3).copy()
uv=np.frombuffer(buf(2),'<f4').reshape(-1,2).copy()
points[:,1]-=points[:,1].min()
points*=2.30
points[:,0]*=-1
normal[:,0]*=-1
uv[:,1]=1-uv[:,1]
V=np.column_stack((points,normal,uv))
indices=np.frombuffer(buf(3),'<u4').reshape(-1,3)[:,::-1]
# Halfspaces form a door aperture that follows the rake of the A and B pillars.
planes=np.array([[1,0,0,-.595],[0,1,0,-.23],[0,-1,0,1.344],[0,.03,1,.174],[0,0,-1,.839],[0,-1.48,-1,2.177],[1,.32,0,-.974]])
values=points@planes[:,:3].T+planes[:,3]
body=[];door=[]
def add(mesh,poly):
    for i in range(1,len(poly)-1):
        mesh.extend([poly[0],poly[i],poly[i+1]])
for idx in indices:
    if (values[idx].max(0)<0).any():body.extend(V[idx]);continue
    poly=list(V[idx])
    for plane in planes:
        if not poly:break
        keep=[];other=[]
        for a,b in zip(poly,poly[1:]+poly[:1]):
            da=a[:3]@plane[:3]+plane[3];db=b[:3]@plane[:3]+plane[3]
            (keep if da>=0 else other).append(a)
            if (da>=0)!=(db>=0):
                p=a+(b-a)*(da/(da-db))
                keep.append(p);other.append(p)
        add(body,other)
        poly=keep
    add(door,poly)
with open('Assets/StreamingAssets/FamilySedan.bytes','wb') as f:
    for group in (body,door):
        vertices,ix=np.unique(np.asarray(group,dtype='<f4'),axis=0,return_inverse=True)
        print(len(vertices),ix.size//3)
        f.write(struct.pack('<II',len(vertices),ix.size))
        f.write(vertices.tobytes());f.write(ix.astype('<i4').tobytes())
    for i in (4,5,6):
        f.write(struct.pack('<I',len(buf(i))));f.write(buf(i))